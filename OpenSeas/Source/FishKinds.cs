// FISH ANIMALS: every fish that can be caught is also a proper animal of its own.
//
// For each fish item in the game (the game's own Fish_*, and any other mod's that is in a fish category) one
// race and one kind of animal are made at startup from the pattern OS_Fish in Defs/Cooking.xml:
//     OS_FishRace_<fish>   the animal: "tuna", with a tuna's size, speed, health, bite and temper
//     OS_FishKind_<fish>   its kind: group size, strength, and its picture in three views
// They are made just before the game makes its own implied defs (corpses, meat), so each gets a corpse and
// everything else an animal written out in XML would have: it is in the wildlife list under its own name,
// has its own information card, can be hunted, tamed by those who can, and butchered.
//
//  - PICTURE. The fourteen fish of the game are drawn by hand (FishArt.Known) and their pictures are shipped
//    in Textures/OpenSeas/FishAnimal (made by Design/fish-preview/tool), as are Vanilla Fishing Expanded's and the
//    cesspit's. Any other fish (and VE's lobster) shows its own item's picture (Graphic_FishAnimal); a shape
//    guessed from its name is painted only for an item with no picture.
//  - BUTCHERED, a fish animal gives its fish (FishPawn), of a quality that follows its rarity and how cleanly
//    it was killed (FishGrade.cs).
//  - EACH HAS A BEST WAY OF BEING TAKEN (Method): harpoon, blade, shot, blast or magic.
//  - They come up with the rest of the sea's life (SeaLife.cs, Surfacing.cs), each in the waters that list its
//    fish as a catch, and live on Ocean Floor's sea floors (its own spawner is told of them).
//
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class FishInfo
    {
        public ThingDef fish;       // the item
        public ThingDef race;
        public PawnKindDef kind;
        public float size = 0.3f, draw = 1f, speed = 3.6f;
        public int method = FishGrade.Harpoon;
        public bool known;          // drawn by hand, its picture shipped
    }

    public static class FishKinds
    {
        public const string Pattern = "OS_Fish";
        public const string TexFolder = "OpenSeas/FishAnimal/";

        // Other mods' fish drawn by hand as animals (Source/AudioGen/cloud/RedrawArt.py): their pictures ship in TexFolder.
        static readonly HashSet<string> Redrawn = new HashSet<string>
        {
            "BMT_BlindCatfish", "BMT_BlindTetra", "BMT_Boneblade", "BMT_CaveAngelFish", "BMT_DevilsPupfish", "BMT_GhostShrimp",
            "BMT_GiantCaveCrab", "BMT_GlowCuttlefish", "BMT_Lumineel", "BMT_RockLobster", "BMT_Rocktooth", "BMT_StoneSalamander",
            "DA_Fish_SnappingTadpole", "Fish_Decacrab", "Fish_GGazer", "Fish_Gutfish", "Fish_Lumiox", "Fish_MarshGrabber",
            "Fish_Mudreg", "Fish_Nightcod", "VCEF_AbyssalEel", "VCEF_ArapaimaItem", "VCEF_BloodLeech", "VCEF_BorealSardine",
            "VCEF_ButterFishItem", "VCEF_CrayfishItem", "VCEF_DuskySprat", "VCEF_FlyingFishItem", "VCEF_ForsakenAnglerfish",
            "VCEF_FreshwaterStingrayItem", "VCEF_FrigidSwimmer", "VCEF_GiantPolarPrawn", "VCEF_HabdakLongfin", "VCEF_Jellyfungus",
            "VCEF_MudSplasherCarp", "VCEF_MutantFlatfish", "VCEF_OcularFish", "VCEF_PinkBlobfish", "VCEF_PropaneBag",
            "VCEF_RawLobster", "VCEF_ShadowFry", "VCEF_ShortfinMakoSharkItem", "VCEF_Slimefish", "VCEF_Spiderfish",
            "VCEF_Spinyfish", "VCEF_Sturgeon"
        };

        static readonly Dictionary<ThingDef, FishInfo> byRace = new Dictionary<ThingDef, FishInfo>();
        static readonly Dictionary<ThingDef, FishInfo> byFish = new Dictionary<ThingDef, FishInfo>();
        static readonly Dictionary<string, FishInfo> byPath = new Dictionary<string, FishInfo>();
        static readonly List<FishInfo> all = new List<FishInfo>();
        static bool made;

        public static List<FishInfo> All { get { return all; } }

        public static FishInfo OfRace(ThingDef race)
        {
            FishInfo i;
            return race != null && byRace.TryGetValue(race, out i) ? i : null;
        }

        public static FishInfo OfFish(ThingDef fish)
        {
            FishInfo i;
            return fish != null && byFish.TryGetValue(fish, out i) ? i : null;
        }

        public static FishInfo OfPath(string path)
        {
            FishInfo i;
            return path != null && byPath.TryGetValue(path, out i) ? i : null;
        }

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                MethodInfo pre = AccessTools.Method(typeof(DefGenerator), "GenerateImpliedDefs_PreResolve");
                if (pre == null) { notes.Add("fish animals: NOT made (the game's def generator was not found)"); return; }
                h.Patch(pre, new HarmonyMethod(typeof(FishKinds), "Implied_Pre"));
                notes.Add("fish animals: an animal of its own for every fish");
            }
            catch (Exception e) { notes.Add("fish animals: NOT made: " + e.Message); }
        }

        static void Implied_Pre()
        {
            if (made) return;
            made = true;
            try { Make(); }
            catch (Exception e) { Log.Error("[Open Seas] fish animals: " + e); }
        }

        // ---- what each fish of the game is like. size, draw size, speed, group, predator, temper, bite, method
        class Trait
        {
            public float size, draw, speed, temper, bite;
            public int gMin, gMax, method;
            public bool predator;
            public string about;
        }

        static Trait T(float size, float draw, float speed, int gMin, int gMax, bool predator, float temper, float bite, int method, string about)
        {
            return new Trait { size = size, draw = draw, speed = speed, gMin = gMin, gMax = gMax, predator = predator, temper = temper, bite = bite, method = method, about = about };
        }

        static Trait TraitOf(ThingDef fish)
        {
            switch (fish.defName)
            {
                case "Fish_Salmon": return T(0.35f, 1.0f, 4.8f, 3, 6, false, 0f, 3f, FishGrade.Harpoon, "It runs in shoals and fights the whole way in.");
                case "Fish_Bass": return T(0.3f, 0.95f, 4.0f, 2, 4, false, 0f, 3f, FishGrade.Harpoon, "A wary fish that keeps to cover.");
                case "Fish_Tilapia": return T(0.25f, 0.85f, 3.4f, 4, 8, false, 0f, 2f, FishGrade.Harpoon, "It shoals thickly and scatters at a shadow.");
                case "Fish_Cod": return T(0.45f, 1.05f, 3.6f, 3, 6, false, 0f, 3f, FishGrade.Harpoon, "A heavy, slow fish of cold water.");
                case "Fish_Bluefish": return T(0.35f, 1.0f, 5.2f, 3, 6, true, 0.15f, 5f, FishGrade.Harpoon, "Fast, and it bites.");
                case "Fish_Guppy": return T(0.06f, 0.5f, 3.0f, 5, 9, false, 0f, 1f, FishGrade.Blade, "Tiny, bright, and never alone: scooped up by hand, not speared.");
                case "Fish_Frostfish": return T(0.3f, 1.1f, 4.6f, 3, 6, false, 0f, 4f, FishGrade.Harpoon, "A long silver fish of freezing water.");
                case "Fish_Catfish": return T(0.5f, 1.15f, 3.0f, 1, 3, false, 0.1f, 4f, FishGrade.Blade, "A bottom feeder with whiskers and a wide, flat head, taken by hand from its hole.");
                case "Fish_Piranha": return T(0.2f, 0.8f, 4.6f, 4, 8, true, 0.85f, 7f, FishGrade.Harpoon, "Small, toothed, and many. Hurt one and the shoal turns.");
                case "Fish_Dogfish": return T(0.8f, 1.4f, 5.0f, 1, 3, true, 0.5f, 10f, FishGrade.Harpoon, "A small shark. It will take a swimmer's leg if it is hungry or hurt.");
                case "Fish_Marlin": return T(1.6f, 2.3f, 6.6f, 1, 2, true, 0.65f, 14f, FishGrade.Harpoon, "A great fish with a spear for a nose, among the fastest things in the sea. It turns on whatever hurts it.");
                case "Fish_Tuna": return T(1.4f, 2.0f, 7.0f, 2, 4, false, 0.1f, 6f, FishGrade.Harpoon, "A heavy, tireless swimmer, all muscle.");
                // the cesspit's layers 5 to 7 and the unbottom (CesspitFish.cs)
                case "Fish_Pit_BlindMaw": return T(0.5f, 1.2f, 2.0f, 1, 1, true, 0.6f, 8f, FishGrade.Harpoon, "Pale, eyeless and wide-mouthed; it finds a diver by the push of their swimming.");
                case "Fish_Pit_NeedleAngler": return T(0.25f, 1.1f, 3.0f, 1, 2, true, 0.4f, 5f, FishGrade.Blade, "A thin black fish trailing one long glittering thread from its chin; what touches the thread is eaten.");
                case "Fish_Pit_Inkwing": return T(0.3f, 1.1f, 3.4f, 2, 4, false, 0.1f, 3f, FishGrade.Harpoon, "An ink-black fish with wing-wide fins freckled violet; it flies through the dark and leaves ink behind.");
                case "Fish_Pit_HushRay": return T(0.45f, 1.2f, 2.4f, 1, 1, false, 0.2f, 4f, FishGrade.Harpoon, "A great black ray that makes no sound at all, even its wings; divers feel the water move as it passes.");
                case "Fish_Pit_Chorister": return T(0.35f, 1.1f, 2.6f, 3, 6, false, 0f, 2f, FishGrade.Harpoon, "Tall and ivory, in choirs that hum; the bone choir's low note is theirs.");
                case "Fish_Pit_BoneCarp": return T(0.45f, 1.15f, 2.4f, 1, 3, false, 0f, 3f, FishGrade.Harpoon, "A pale carp whose dark bars lie just where its ribs are, so it looks like its own skeleton.");
                case "Fish_Pit_MarrowEel": return T(0.35f, 1.3f, 3.0f, 1, 2, true, 0.4f, 6f, FishGrade.Blade, "A pink-cream eel that lives inside the great white stones of the bone choir; it bites if found.");
                case "Fish_Pit_Twinfish": return T(0.3f, 1.0f, 3.2f, 2, 2, false, 0f, 2f, FishGrade.Harpoon, "A silver fish shaped the same above and below, always found in pairs, as if one were the other's reflection.");
                case "Fish_Pit_Glassjaw": return T(0.4f, 1.2f, 3.4f, 1, 1, true, 0.5f, 7f, FishGrade.Harpoon, "A clear predator with a jaw like a glass trap; on the mirror floor it is two of everything, teeth included.");
                case "Fish_Pit_PaleSole": return T(0.3f, 0.95f, 2.4f, 1, 2, false, 0f, 2f, FishGrade.Harpoon, "A sole so pale it lies on the mirror floor as a white shape with no reflection.");
                case "Fish_Pit_StarlessEel": return T(0.4f, 1.4f, 3.0f, 1, 2, true, 0.5f, 7f, FishGrade.Blade, "A black eel with a few white specks, like a night with most of its stars gone out.");
                case "Fish_Pit_Crownfish": return T(0.5f, 1.2f, 2.6f, 1, 1, false, 0.3f, 5f, FishGrade.Harpoon, "A deep purple fish with a crown of gold-tipped spines; it is said to be the queen of the unbottom.");
                case "Fish_Pit_Drifter": return T(0.45f, 1.2f, 1.8f, 1, 1, false, 0f, 2f, FishGrade.Harpoon, "A slow flat drifter mottled with glowing teal; it seems to come up from further down than anything.");
                // the cesspit's layers 1 to 4 (CesspitFish.cs)
                case "Fish_Pit_VelvetRay": return T(0.4f, 1.1f, 2.6f, 1, 2, false, 0.1f, 3f, FishGrade.Harpoon, "A soft plum ray, like a cushion with a tail, that settles on the weedbeds and lets the silt cover it.");
                case "Fish_Pit_CoralEyeSnapper": return T(0.3f, 0.95f, 3.4f, 2, 4, true, 0.15f, 4f, FishGrade.Harpoon, "A coral-red snapper with a great gold eye; it sees a diver long before the diver sees it.");
                case "Fish_Pit_SleepyGrouper": return T(0.7f, 1.5f, 2.0f, 1, 1, false, 0.05f, 6f, FishGrade.Harpoon, "Huge, mottled and almost always asleep; it wakes only to swallow.");
                case "Fish_Pit_WeedSprite": return T(0.06f, 0.5f, 3.8f, 4, 8, false, 0f, 1f, FishGrade.Blade, "A little green frill of a fish that hides in the weed, in flocks.");
                case "Fish_Pit_ShardPike": return T(0.4f, 1.2f, 4.2f, 1, 2, true, 0.4f, 7f, FishGrade.Harpoon, "A long ice-pale pike barred with white like broken glass; it strikes from between the spires.");
                case "Fish_Pit_MirrorGar": return T(0.3f, 1.2f, 4.0f, 2, 4, true, 0.2f, 5f, FishGrade.Blade, "A silver needle of a gar; in the glass forest it shows a diver their own face.");
                case "Fish_Pit_Bellfish": return T(0.3f, 1.0f, 2.6f, 1, 3, false, 0f, 2f, FishGrade.Harpoon, "Round and golden, it rings faintly when it bumps a spire.");
                case "Fish_Pit_HollowCod": return T(0.5f, 1.2f, 3.0f, 2, 4, false, 0f, 3f, FishGrade.Harpoon, "A pale cod you can half see through, as if it were made of the glass it swims among.");
                case "Fish_Pit_Lumenfish": return T(0.2f, 0.85f, 3.2f, 2, 5, false, 0f, 2f, FishGrade.Blade, "Dark blue, dotted with lights; schools of them are the only stars on the twilight shelf.");
                case "Fish_Pit_LampJaw": return T(0.4f, 1.1f, 2.2f, 1, 1, true, 0.6f, 9f, FishGrade.Harpoon, "All mouth and teeth, with a yellow light hung in front of them; it waits for what comes to the light.");
                case "Fish_Pit_FrostHake": return T(0.35f, 1.1f, 3.4f, 2, 4, false, 0f, 3f, FishGrade.Harpoon, "A slim frosted hake; its blood does not freeze, and its flesh stays cold in the hand.");
                case "Fish_Pit_GhostSole": return T(0.3f, 0.95f, 2.4f, 1, 2, false, 0f, 2f, FishGrade.Harpoon, "A sole so pale it is a ghost on the dark slate; it is felt for, not seen.");
                case "Fish_Pit_EmberGoby": return T(0.06f, 0.5f, 3.0f, 3, 6, false, 0.1f, 1f, FishGrade.Blade, "A little black goby speckled with orange; it sits on the vent crust and glows like a coal.");
                case "Fish_Pit_VentEel": return T(0.35f, 1.4f, 3.0f, 1, 2, true, 0.5f, 7f, FishGrade.Blade, "A rust-red eel saddled with yellow that lives in the vents themselves; it bites.");
                case "Fish_Pit_AshTetra": return T(0.04f, 0.45f, 4.0f, 6, 12, false, 0f, 1f, FishGrade.Blade, "Ash-grey with one red line, in great shoals that turn all at once in the hot water.");
                case "Fish_Pit_BoilingBream": return T(0.45f, 1.15f, 2.8f, 1, 3, false, 0.1f, 4f, FishGrade.Harpoon, "A deep bream, red as if cooked, beaded with white bubbles; it swims where the water boils.");
                // the cesspit's crystal shallows (CesspitFish.cs)
                case "Fish_Pit_GlassMinnow": return T(0.04f, 0.42f, 3.8f, 6, 12, false, 0f, 1f, FishGrade.Blade, "So clear its spine shows through it; a shoal is all but invisible until it turns.");
                case "Fish_Pit_PrismPerch": return T(0.2f, 0.82f, 3.4f, 2, 5, true, 0.15f, 3f, FishGrade.Harpoon, "Every scale a little prism. Spiny and greedy, it snaps at anything smaller than itself.");
                case "Fish_Pit_Sunsucker": return T(0.3f, 0.95f, 2.2f, 1, 2, false, 0f, 2f, FishGrade.Harpoon, "A gold disc that lies on the sand and drinks the sun through its back; it is gigged where it lies.");
                case "Fish_Pit_CrystalRibbon": return T(0.3f, 1.3f, 3.0f, 1, 2, false, 0.1f, 3f, FishGrade.Blade, "A clear ribbon with a fin the whole way along. Grabbed behind the head, not stabbed.");
                case "Fish_Pit_BubbleCarp": return T(0.2f, 0.85f, 2.4f, 2, 4, false, 0f, 2f, FishGrade.Blade, "Puffed and pink; it blows a bubble when frightened and hides behind it, which never works.");
                // the cesspit's creatures that are not fish (PitCreatures.cs; drawn by Source/AudioGen/cloud/CreatureArt.py)
                case "Fish_Pit_CoralbackCrab": return T(0.35f, 1.0f, 2.4f, 1, 3, false, 0.25f, 6f, FishGrade.Blade, "A red crab with a living reef on its back; it walks sideways, waves the bigger claw, and pinches.");
                case "Fish_Pit_LamplighterOctopus": return T(0.5f, 1.3f, 3.0f, 1, 1, true, 0.15f, 5f, FishGrade.Blade, "A teal octopus with lights along its arms; it lives in the drowned houses and lights them up at night.");
                case "Fish_Pit_LanternJelly": return T(0.25f, 1.1f, 1.4f, 3, 7, false, 0f, 4f, FishGrade.Blade, "A pink bell with a lamp inside, trailing threads that sting whatever brushes them.");
                case "Fish_Pit_FrostshellTurtle": return T(0.9f, 1.6f, 2.2f, 1, 2, false, 0.05f, 7f, FishGrade.Harpoon, "A great sea turtle with a shell like old ice; slow, very old, and it has seen divers before.");
                case "Fish_Pit_KelpSeal": return T(0.9f, 1.6f, 4.4f, 2, 4, true, 0.1f, 8f, FishGrade.Harpoon, "A gold-brown seal that hunts fish through the kelp, quick and curious; it will come close to look at a diver.");
                case "Fish_Pit_MourningWhale": return T(4.5f, 5.5f, 3.2f, 1, 2, false, 0.2f, 22f, FishGrade.Harpoon, "A whale of slate and white with pale streaks running from its eyes. It comes to the whale fall and stays there, singing.");
                case "Fish_Pit_RimeSerpent": return T(1.2f, 2.4f, 4.0f, 1, 1, true, 0.9f, 14f, FishGrade.Harpoon, "A frost-white sea serpent, banded dark, with red eyes. It comes out among the brinicles at night, and it bites.");
                case "Fish_Pit_AmberAmmonite": return T(0.4f, 1.2f, 2.0f, 1, 3, false, 0f, 4f, FishGrade.Harpoon, "A coiled shell from the oldest seas, striped amber, with a soft many-armed animal looking out of it. It should not be alive.");
                case "Fish_Pit_IronclawScorpion": return T(1.1f, 2.0f, 3.0f, 1, 2, true, 0.8f, 13f, FishGrade.Blade, "A sea scorpion as long as a person, plated like old iron, with long toothed claws; a hunter from before there were fish.");
                case "Fish_Pit_AuroraLongneck": return T(2.2f, 3.4f, 3.8f, 1, 2, true, 0.45f, 16f, FishGrade.Harpoon, "A long-necked swimming reptile from a sea that dried up long ago, with stripes along its back that glow like the aurora.");
                case "Fish_Pit_MoonCuttle": return T(0.3f, 1.1f, 3.0f, 1, 3, true, 0.1f, 4f, FishGrade.Blade, "A silver cuttlefish whose dark bands ripple over it like moonlight through water; it hunts the drowned garden at night.");
                case "Fish_Pit_GhostShrimp": return T(0.15f, 0.7f, 2.4f, 1, 2, false, 0.05f, 2f, FishGrade.Blade, "A legless lizard pale as frosted glass; take hold of its tail and the tail breaks off, wriggling, and the lizard is gone.");
                case "Fish_Pit_ChoirSpider": return T(0.35f, 1.1f, 1.2f, 1, 2, false, 0.15f, 4f, FishGrade.Blade, "A bone-pale tuatara with a soft crest down its back, of a line older than the dinosaurs, that walks the bone choir slowly at night and is the coldest thing there.");
                case "Fish_Pit_MirrorStar": return T(0.2f, 0.9f, 0.6f, 2, 4, false, 0f, 1f, FishGrade.Blade, "A flat sea urchin silver as the mirror floor, bumpy with white, with short thick spines; it lies under the floor by day and crawls out over its own reflection at night.");
                case "Fish_Pit_UnbottomWyrm": return T(2.0f, 3.2f, 4.0f, 1, 1, true, 1.0f, 20f, FishGrade.Harpoon, "A sabre-toothed hunter from before the dinosaurs, as long as a boat, black with a pale violet crest and violet lights along its sides, that rises out of the unbottom at night.");
                case "Fish_Pit_NightMoray": return T(0.5f, 1.6f, 3.6f, 1, 2, true, 0.4f, 8f, FishGrade.Blade, "A green moray spotted with yellow; by day it is a head in a hole in the reef, at night it is everywhere.");
                case "Fish_Pit_KelpDragon": return T(0.15f, 0.9f, 1.2f, 1, 2, false, 0f, 1f, FishGrade.Blade, "A golden sea horse hung all over with leaves, so like the kelp it is found only at night, when it lets go and drifts.");
                case "Fish_Pit_FrostKrill": return T(0.04f, 0.42f, 3.2f, 8, 14, false, 0f, 1f, FishGrade.Blade, "A pink krill that glows blue; at night it comes up through the ice grotto in clouds.");
                case "Fish_Pit_CobbleCrab": return T(0.3f, 0.95f, 2.6f, 2, 4, false, 0.1f, 3f, FishGrade.Blade, "A round slate-grey guineafowl dotted white like worn paving, with a bony helmet on its head; it walks the sunken city's streets in twos and threes, and shrieks.");
                case "Fish_Pit_GraveHag": return T(0.3f, 1.3f, 2.4f, 3, 6, false, 0f, 2f, FishGrade.Blade, "A pink, slimy, eyeless-looking eel that comes at night to the whale fall to eat the bones from inside.");
                case "Fish_Pit_AuroraStar": return T(0.2f, 0.9f, 0.8f, 2, 4, false, 0f, 1f, FishGrade.Blade, "A dark green starfish dotted with lights, out on the aurora shelf by day; at night it puts its lights out and hides.");
                case "Fish_Pit_CinderCrab": return T(0.25f, 0.8f, 2.2f, 1, 3, false, 0.3f, 3f, FishGrade.Blade, "A hand-long black beetle blotched with glowing orange like coals, that walks the lava gardens' black glass by day; hurt it and it fires a boiling spray from its tail.");
                case "Fish_Pit_LavaNewt": return T(0.6f, 1.4f, 3.2f, 1, 2, true, 0.6f, 9f, FishGrade.Harpoon, "A black newt as long as a dog, cracked all over with glowing orange, with red feathery gills; it hunts the lava gardens at night and does not like divers.");
                case "Fish_Pit_TarBeetle": return T(0.2f, 0.9f, 3.4f, 2, 5, true, 0.2f, 4f, FishGrade.Blade, "A glossy black diving beetle as big as a hand that rows through the tar pits by day with its hairy back legs.");
                case "Fish_Pit_TarCroc": return T(2.4f, 3.6f, 4.0f, 1, 1, true, 0.95f, 18f, FishGrade.Harpoon, "A sea crocodile from long before people: long jaws, paddles for legs and a fin on its tail. It lies in the tar pits at night, and it takes divers.");
                case "Fish_Pit_BrimstoneShrimp": return T(0.03f, 0.35f, 2.4f, 6, 12, false, 0f, 1f, FishGrade.Blade, "A small olive fly dusted sulphur-yellow that crawls down under the water of the sulphur springs inside a bubble of air, in swarms, to graze the crusts.");
                case "Fish_Pit_SulphurBell": return T(0.15f, 0.6f, 2.0f, 3, 6, false, 0f, 2f, FishGrade.Blade, "A long dull-brown click beetle with two round lamps on its shoulders that shine sulphur yellow-green; at night they rise off the springs in drifts.");
                case "Fish_Pit_VeilJelly": return T(0.1f, 0.7f, 1.6f, 3, 7, false, 0f, 2f, FishGrade.Blade, "A clear ribbon of a swimming worm with a row of violet-lit paddles down each side, shed from the glowing curtain by day to drift between the chains.");
                case "Fish_Pit_CloakSquid": return T(0.35f, 1.2f, 3.4f, 1, 2, true, 0.3f, 5f, FishGrade.Blade, "A big blood-red hunting bat with broad dark wings it folds round itself like a cloak; at night it hangs among the glowing chains, wrapped up, and drops on what drifts too close.");
                case "Fish_Pit_BrineShrimp": return T(0.03f, 0.35f, 2.6f, 8, 14, false, 0.4f, 1f, FishGrade.Blade, "A little red ant that floats on the brine lake in rafts of thousands, legs locked together; by day the rafts drift along the shore like red clouds, and they sting.");
                case "Fish_Pit_BrineLeech": return T(0.3f, 1.3f, 2.6f, 2, 4, true, 0.7f, 5f, FishGrade.Blade, "A dark red leech as long as an arm that comes out of the brine at night and fastens on to whatever is warm.");
                case "Fish_Pit_LatticeCrab": return T(0.25f, 0.9f, 0.8f, 2, 4, false, 0.1f, 3f, FishGrade.Blade, "A sea snail with a low cone of a shell crusted all round with broken pieces of glass sponge that it glues on as it grows; by day it hitches slowly along the sponge cathedral's aisles.");
                case "Fish_Pit_GlassOctopus": return T(0.35f, 1.2f, 2.8f, 1, 1, true, 0.1f, 4f, FishGrade.Blade, "An octopus you can see straight through, with only its eyes and gut showing. At night it comes out of the sponges.");
                case "Fish_Pit_BarnacleTurtle": return T(1.0f, 1.7f, 1.8f, 1, 2, false, 0.15f, 8f, FishGrade.Harpoon, "A heavy, hippo-like grazer with forward tusks and a back crusted with barnacles that wades the ship graveyard by day, scraping the weed off the wrecks.");
                case "Fish_Pit_WreckConger": return T(1.0f, 2.2f, 3.6f, 1, 1, true, 0.85f, 12f, FishGrade.Harpoon, "A grey conger eel as thick as a leg that lives in the wrecks and comes out at night. It takes divers who look inside.");
                case "Fish_Pit_Krakenling": return T(0.45f, 1.2f, 3.0f, 2, 4, true, 0.2f, 4f, FishGrade.Blade, "A small red octopus that crawls among the great tentacles by day. Everyone hopes it is not what it looks like.");
                case "Fish_Pit_Kraken": return T(5.0f, 6.5f, 3.4f, 1, 1, true, 1.0f, 26f, FishGrade.Harpoon, "The kraken: an octopus bigger than a boat, dark red with gold lights. It comes into its garden at night, and it hunts divers.");
                case "Fish_Pit_PearlStar": return T(0.2f, 0.8f, 3.0f, 2, 4, false, 0.05f, 2f, FishGrade.Blade, "A stocky black-and-pearl shorebird with a long orange-red bill that it stabs between the giant clams' lips by day to cut them open, and sometimes swallows the pearl.");
                case "Fish_Pit_Nautilus": return T(0.4f, 1.2f, 2.2f, 1, 3, false, 0f, 3f, FishGrade.Harpoon, "A nautilus, white shell striped rust-brown, older as a kind than almost anything. It rises over the pearl beds at night.");
                case "Fish_Pit_MantisShrimp": return T(0.3f, 0.9f, 1.6f, 1, 2, true, 0.5f, 6f, FishGrade.Blade, "A fat pale electric catfish, soft and whiskered, that sits by day in the mouths of the prism caves; what comes too close it shocks, and as it fires the crystals round it light up in every colour.");
                case "Fish_Pit_CombJelly": return T(0.2f, 1.0f, 1.4f, 3, 6, false, 0f, 2f, FishGrade.Blade, "A clear jelly with rows of tiny combs along it that flash every colour as they beat; at night the prism caves are full of them.");
                case "Fish_Pit_Trilobite": return T(0.25f, 0.95f, 1.6f, 2, 5, false, 0f, 2f, FishGrade.Blade, "A trilobite, alive: a ridged shell in three lobes with crescent eyes, from seas before there were fish. By day they crawl over the fossils of their own kind.");
                case "Fish_Pit_Mosasaur": return T(3.0f, 4.2f, 4.6f, 1, 1, true, 1.0f, 22f, FishGrade.Harpoon, "A sea reptile as long as a boat, with long toothed jaws and a fin on its tail, from before people; it hunts the fossil bed at night, and divers too.");
                case "Fish_Pit_CometCrab": return T(0.2f, 0.7f, 0.5f, 2, 5, false, 0.0f, 2.0f, FishGrade.Blade, "A night-blue sea urchin whose long gold-tipped spines all stream one way like a comet's tail, that picks over the fallen stars by day eating the little lights; grab it and its spines go in.");
                case "Fish_Pit_StarWhale": return T(5.0f, 6.0f, 1.4f, 1, 1, false, 0.1f, 8.0f, FishGrade.Harpoon, "A siphonophore longer than any whale, a drifting chain of glassy bells and lights the colour of the night sky, that comes down among the fallen stars at night and drifts from one to the next as if looking for a particular one; brush its threads and they sting.");
                case "Fish_Pit_BoneScorpion": return T(0.6f, 1.6f, 3.0f, 1, 2, true, 0.8f, 10f, FishGrade.Blade, "A huge heavy seabird, bone-white flecked grey, with a massive hooked bill, that walks the leviathan's road by day tearing at what is left. It drives off anything at a carcass, divers too.");
                case "Fish_Pit_GrottoBull": return T(6.5f, 8.0f, 3.0f, 1, 1, false, 0f, 24f, FishGrade.Harpoon, "The Grotto Bull: a bull walrus the size of a boat, with tusks like spears of ice. A leviathan of the ice grotto; it keeps its grotto, and warns before it fights.");
                case "Fish_Pit_Ironfoot": return T(7.5f, 8.5f, 1.4f, 1, 1, false, 0f, 28f, FishGrade.Harpoon, "The Ironfoot: a scaly-foot snail as big as a house, its foot plated in scales of iron and its shell black and smoking. A leviathan of the brine vents; it grazes the chimneys on its round and turns on whoever takes from them.");
                case "Fish_Pit_WreckBorer": return T(7.5f, 9.5f, 2.0f, 1, 1, false, 0f, 24f, FishGrade.Harpoon, "The Wreck-Borer: a shipworm grown long enough to bore a ship's keel from end to end, with two shell-blades on its head like a plough. A leviathan of the ship graveyard; take its wrecks apart loudly enough and it comes under the silt to see what is eating them.");
                case "Fish_Pit_LashViper": return T(7.0f, 9.0f, 2.6f, 1, 1, false, 0f, 22f, FishGrade.Harpoon, "The Lash Viper: an eyelash viper grown as long as a river barge, yellow as the open eye's iris, with crests of stiff scales over its eyes like lashes, that lives coiled among the eye's lash fans and strikes with venom.");
                case "Fish_Pit_SteepleCrab": return T(7.5f, 9.5f, 1.8f, 1, 1, false, 0f, 24f, FishGrade.Harpoon, "The Steeple Crab: a hermit crab as big as a house that carries the sunken city's church steeple on its back, the bell still in the belfry. A leviathan of the sunken city; take the town's houses apart and it comes to see who is taking its shells.");
                case "Fish_Pit_TheOther": return T(7.0f, 9.0f, 3.0f, 1, 1, false, 0f, 20f, FishGrade.Harpoon, "The Other: a pale ribbon as long as a street, silvered all over like the back of a looking glass, its face a smooth oval of mirror. It lives on the other side of the mirror floor and comes up only when two divers look into it across the seam.");
                case "Fish_Pit_Hoardmother": return T(7.5f, 9.5f, 2.4f, 1, 1, false, 0f, 26f, FishGrade.Harpoon, "The Hoardmother: the she-kraken whose arms curl up out of the floor of the kraken's garden, pale as a drowned candle, her mantle the size of a house. A leviathan of the kraken's garden; rob her hoard or her eggs, or kill her children, and she comes up out of the deepest hole.");
                case "Fish_Pit_Stormwing": return T(7.5f, 9.5f, 2.6f, 1, 1, false, 0f, 26f, FishGrade.Harpoon, "The Stormwing: a storm ray as wide as a cloudbank, slate grey above with a thunderhead's white along its wings, its belly lit by the storm it carries. A leviathan of the drowned sky; it comes down when the storm has gathered, sooner if its ball lightning or the weathervanes are taken.");
                case "Fish_Pit_Cantor": return T(8.0f, 10.0f, 2.2f, 1, 1, false, 0f, 28f, FishGrade.Harpoon, "The Cantor: a pale fish as long as the bone choir, its skin so thin the ribs show through, a throat that swells like an organ's bellows and a row of hollow bone spines down its back that sound like pipes when it breathes. The choir's hum is it, singing in its sleep.");
                case "Fish_Pit_Lightcatcher": return T(8.0f, 10.0f, 2.2f, 1, 1, false, 0f, 28f, FishGrade.Harpoon, "The Lightcatcher: a ray of living glass as wide as a clearing and as clear as water, lying so still among the glass spires that divers walk over its edge. The light in the glass forest comes down in pieces because it catches it.");
                case "Fish_Pit_PitchWyrm": return T(8.0f, 10.0f, 2.4f, 1, 1, false, 0f, 28f, FishGrade.Harpoon, "The Pitch Wyrm: a wyrm as long as a street and as black as the pitch it lives in, glossy and blind, with a salamander's frills and eyes like coals. The tar pits are one pit underneath, and it moves through all of it, coming up out of whichever pit is nearest.");
                case "Fish_Pit_Vesper": return T(8.0f, 9.0f, 2.2f, 1, 1, false, 0f, 30f, FishGrade.Harpoon, "The Vesper: a vampire squid the size of a barn, a cloak of black-red webbing between eight spined arms, fins like ears, and blue eyes the size of plates. It has no ink; it makes light, and it comes up out of the abyss at dusk.");
                case "Fish_Pit_Clearblood": return T(8.0f, 9.0f, 2.4f, 1, 1, false, 0f, 30f, FishGrade.Harpoon, "The Clearblood: a crocodile icefish the size of a whale, long flat jaws and a body as clear as frosted glass with its bones showing through, and no red in it anywhere; its blood is clear as water. It comes up through the brinicle field's salt crust in the cold, and sooner when its larder is robbed or a fishing hole is cut in its field.");
                case "Fish_Pit_Fleeceworm": return T(8.0f, 9.0f, 2.2f, 1, 1, false, 0f, 30f, FishGrade.Harpoon, "The Fleeceworm: a Pompeii worm the length of a whale that lives down the sulphur springs' chimneys, its back grown over with a white fleece a foot deep and a crown of blood-red plumes at its head.");
                case "Fish_Pit_CinderIguana": return T(8.0f, 9.0f, 2.2f, 1, 1, false, 0f, 30f, FishGrade.Harpoon, "The Cinder Iguana: a marine iguana as long as a ship that basks on the black glass of the lava gardens, its crest a row of saw-tooth spines and its old face crusted white with the salt it sneezes.");
                case "Fish_Pit_Chainmother": return T(8.0f, 9.0f, 2.0f, 1, 1, false, 0f, 30f, FishGrade.Harpoon, "The Chainmother: a siphonophore as long as a street, a chain of hundreds of animals on one stem, a glass float at its head lit blue from within and curtains of stinging threads hanging down its whole length, all of it running with light.");
                case "Fish_Pit_Quern": return T(8.0f, 9.0f, 2.4f, 1, 1, false, 0f, 30f, FishGrade.Harpoon, "The Quern: an eagle ray as wide as a barn, dark on the back and dappled with spots as white as pearl, with a tail like a whip and two ridged plates of tooth like millstones in its mouth, that it cracks the giant clams of the pearl beds with, shell and all.");
                case "Fish_Pit_Barrenmaker": return T(8.0f, 9.0f, 2.2f, 1, 1, false, 0f, 30f, FishGrade.Harpoon, "The Barrenmaker: a purple sea urchin as big as a chapel that eats the kelp cathedral down to bare rock, its spines as long as lances and its mouth five white teeth in a ring.");
                case "Fish_Pit_Skygazer": return T(8.0f, 9.0f, 2.2f, 1, 1, false, 0f, 30f, FishGrade.Harpoon, "The Skygazer: a stargazer the size of a whale that lies buried in the dust under the biggest fallen star with only its upturned eyes showing, speckled white all over like the night sky, with electric organs behind its eyes as big as a cart.");
                case "Fish_Pit_Shroud": return T(8.0f, 9.0f, 2.2f, 1, 1, false, 0f, 30f, FishGrade.Harpoon, "The Shroud: a phantom jelly the size of a chapel, a bell as wide as a house dark red like old wine, and four arms like curtains trailing sixty feet, every inch of them stinging.");
                case "Fish_Pit_Smasher": return T(7.0f, 8.0f, 2.8f, 1, 1, false, 0f, 30f, FishGrade.Harpoon, "The Smasher: a peacock mantis shrimp as long as a boat, armoured in every colour of the reef, with eyes on stalks that see sixteen colours and clubs that strike so fast the water boils.");
                case "Fish_Pit_ZodiacRay": return T(7.0f, 9.0f, 3.0f, 1, 1, false, 0f, 20f, FishGrade.Harpoon, "The Zodiac Ray: a manta as wide as the dome's aisle is long, black as the dome, her back a star chart of a sky that never was. She comes down only when her picture is made.");
                case "Fish_Pit_Listener": return T(7.5f, 9.5f, 2.4f, 1, 1, false, 0f, 24f, FishGrade.Harpoon, "The Listener: a blind wyrm as long as a barge, moon-pale and soft, ringed like an earthworm and pitted like the craters, with no eyes but two great fans of ears held up and turning. A leviathan of the hollow moon, it lives under the dust in the quietest place in the pit and comes up when there is noise. It hunts whoever it last heard, and cannot find a diver who is quiet.");
                case "Fish_Pit_OldJaw": return T(7.0f, 9.0f, 2.6f, 1, 1, false, 0f, 26f, FishGrade.Harpoon, "The Old Jaw: a placoderm as long as a boat from the seas before the seas, the front third of it a helmet of riveted bone plates, with two blades of bone for jaws. A leviathan of the fossil bed; blood in the water brings it.");
                case "Fish_Pit_AmberSleeper": return T(7.0f, 9.0f, 1.8f, 1, 1, false, 0f, 26f, FishGrade.Harpoon, "The Amber Sleeper: a lobe-finned fish as long as a ship from the first seas, caught in the amber trench's wall since before these seas were. A leviathan of the amber trench; crack enough of the amber and it wakes, crusted in resin and angry.");
                case "Fish_Pit_LanternThief": return T(7.0f, 9.0f, 3.4f, 1, 1, false, 0f, 26f, FishGrade.Harpoon, "The Lantern Thief: a gulper the size of a whale, nearly all mouth, with one blue light on a rod over its jaws. A leviathan of the pressing dark; it eats lights, and what carries them.");
                case "Fish_Pit_Leviathan": return T(6.0f, 7.0f, 4.4f, 1, 1, true, 1.0f, 30f, FishGrade.Harpoon, "The leviathan: a sea serpent black and gold, longer than any map shows, that passes along its road at night. It sees divers from far away.");
                case "Fish_Pit_MoonSpider": return T(0.3f, 1.0f, 2.6f, 1, 3, false, 0.1f, 3f, FishGrade.Blade, "A rat-shaped animal with no spines, white-faced and silver-grey, with a long naked tail, that noses over the hollow moon's dust by day leaving tracks like stitches. It stinks of onions.");
                case "Fish_Pit_MoonJelly": return T(0.25f, 1.1f, 1.3f, 3, 7, false, 0f, 3f, FishGrade.Blade, "A pale white jelly with four violet rings, that rises over the hollow moon at night like a lot of little moons.");
                case "Fish_Pit_MawNewt": return T(0.3f, 1.1f, 4.2f, 2, 3, true, 0.4f, 5f, FishGrade.Blade, "A hairy pale-tan hunter in two parts, not a spider, with two enormous forward jaws marked red, that runs between the black maw's great teeth snatching at whatever they catch.");
                case "Fish_Pit_Gulper": return T(1.2f, 2.4f, 3.4f, 1, 1, true, 0.9f, 14f, FishGrade.Harpoon, "A black eel that is mostly mouth, with red lights along it; at night it comes out of the black maw, and it swallows divers whole if it can.");
                case "Fish_Pit_MimicOctopus": return T(0.3f, 1.1f, 2.6f, 1, 2, false, 0.1f, 4f, FishGrade.Blade, "A sand-coloured octopus that pretends to be other things: a sole, a lionfish, an eel. It hunts the reef's crabs by day.");
                case "Fish_Pit_ReefProwler": return T(1.6f, 2.6f, 4.8f, 1, 3, true, 0.9f, 14f, FishGrade.Harpoon, "A grey shark with white-tipped fins that sleeps in the reef's caves by day and hunts the coral at night, divers included.");
                case "Fish_Pit_Helicoprion": return T(1.4f, 2.4f, 4.2f, 1, 2, true, 0.3f, 12f, FishGrade.Harpoon, "A shark from before the dinosaurs with a spiral saw of teeth in its lower jaw; it cuts through the kelp's shoals by day.");
                case "Fish_Pit_WolfEel": return T(0.6f, 1.6f, 2.4f, 1, 2, true, 0.2f, 6f, FishGrade.Harpoon, "A long spotted grey eel with a grumpy face that crunches urchins under the kelp at night.");
                case "Fish_Pit_Tuskwhale": return T(0.4f, 0.9f, 2.0f, 2, 5, false, 0.05f, 3f, FishGrade.Blade, "A muskrat, a stocky brown water rat with a flat scaly tail it sculls with, whose family lives under the ice grotto's roof by day and comes up to breathe at the air caught in the cracks; it is shy, and its thick fur is worth a great deal.");
                case "Fish_Pit_Dunkleosteus": return T(2.4f, 3.6f, 3.8f, 1, 1, true, 1.0f, 18f, FishGrade.Harpoon, "An armoured fish from the seas before the dinosaurs, with bone blades for teeth; it hunts under the ice at night, divers too.");
                case "Fish_Pit_Archelon": return T(2.0f, 3.0f, 2.0f, 1, 2, false, 0.05f, 16f, FishGrade.Harpoon, "A sea turtle as wide as a cart from the age of the great reptiles, that suns itself in the sunken city's squares.");
                case "Fish_Pit_GargoyleRay": return T(0.4f, 1.2f, 3.2f, 1, 2, true, 0.15f, 3f, FishGrade.Blade, "A stone-grey flying lizard with two little horns over its eyes, that sits on the sunken city's roofs like a carving and glides the streets at night on wings of skin.");
                case "Fish_Pit_SleeperShark": return T(2.0f, 3.0f, 1.6f, 1, 2, true, 0.1f, 14f, FishGrade.Harpoon, "A slow, very old brown shark that tears at the whale fall by day and does not seem to see divers.");
                case "Fish_Pit_Megalodon": return T(5.0f, 6.5f, 5.0f, 1, 1, true, 1.0f, 30f, FishGrade.Harpoon, "The great prehistoric shark, scarred, longer than a whale; it comes to the whale fall at night and eats anything there, divers included.");
                case "Fish_Pit_FrostRay": return T(0.5f, 1.3f, 2.4f, 1, 3, false, 0.05f, 4f, FishGrade.Blade, "A pale blue skate dotted with white that lies invisible on the brinicle field's salt by day.");
                case "Fish_Pit_LeopardSeal": return T(1.4f, 2.2f, 4.6f, 1, 1, true, 0.8f, 12f, FishGrade.Harpoon, "A long spotted grey seal with a reptile's head that hunts the brinicle field at night, divers too.");
                case "Fish_Pit_Mola": return T(1.6f, 2.4f, 1.4f, 1, 2, false, 0f, 14f, FishGrade.Harpoon, "A tall grey sunfish that is all head, drifting through the bloom by day and eating jellies.");
                case "Fish_Pit_LionsMane": return T(1.2f, 2.0f, 0.8f, 1, 2, true, 0.1f, 3f, FishGrade.Blade, "The biggest jelly there is, red-gold, trailing tentacles longer than a whale through the bloom at night. It stings.");
                case "Fish_Pit_BoxJelly": return T(0.15f, 0.8f, 2.0f, 2, 5, true, 0.4f, 1f, FishGrade.Blade, "A clear, nearly invisible jelly with eyes and a sting that stops hearts; at night it swims toward divers' lights.");
                case "Fish_Pit_Anomalocaris": return T(0.7f, 1.4f, 3.0f, 1, 2, true, 0.5f, 6f, FishGrade.Harpoon, "The hunter of the first seas: flapped red body, fan tail, two spiked arms. It hunts the amber trench by day.");
                case "Fish_Pit_Ichthyosaur": return T(1.8f, 2.8f, 5.0f, 1, 3, true, 0.4f, 14f, FishGrade.Harpoon, "A dolphin-shaped sea reptile from before people, needle-snouted and huge-eyed, hunting the amber trench at night.");
                case "Fish_Pit_Beluga": return T(2.0f, 3.0f, 3.2f, 2, 4, false, 0.05f, 16f, FishGrade.Harpoon, "A small white whale with a smiling face that sings under the aurora shelf by day.");
                case "Fish_Pit_AuroraOrca": return T(3.6f, 4.8f, 5.0f, 1, 3, true, 1.0f, 24f, FishGrade.Harpoon, "A black whale whose white patches glow green, hunting the aurora shelf in packs at night, divers too.");
                case "Fish_Pit_EmberIsopod": return T(0.5f, 1.2f, 1.8f, 1, 3, false, 0.05f, 4f, FishGrade.Blade, "A giant black sea-woodlouse with glowing orange seams that eats what the lava has cooked, by day.");
                case "Fish_Pit_MagmaWyrm": return T(2.0f, 3.4f, 4.0f, 1, 1, true, 0.9f, 14f, FishGrade.Harpoon, "A centipede longer than a cart, banded black and glowing red, that lies in the lava's cracks by day and comes out at night to hunt divers; its bite burns.");
                case "Fish_Pit_PitchConch": return T(0.2f, 0.9f, 0.6f, 2, 4, false, 0f, 2f, FishGrade.Blade, "A glossy black sea snail with an orange foot that slides over the tar without sticking, by day.");
                case "Fish_Pit_Basilosaurus": return T(3.6f, 5.0f, 4.0f, 1, 1, true, 0.9f, 24f, FishGrade.Harpoon, "A serpent-thin early whale with a long-toothed jaw that hunts the tar pits at night; divers too.");
                case "Fish_Pit_SulphurSlug": return T(0.1f, 0.6f, 0.5f, 2, 5, false, 0.05f, 1f, FishGrade.Blade, "A bright yellow sea slug frilled with orange that crawls on the sulphur springs' crusts by day.");
                case "Fish_Pit_ScalyFoot": return T(0.2f, 0.9f, 0.5f, 2, 4, false, 0f, 2f, FishGrade.Harpoon, "A snail with an iron-plated shell and iron scales on its red foot that comes out over the sulphur springs at night.");
                case "Fish_Pit_ChainSiphon": return T(0.6f, 1.6f, 0.8f, 1, 2, true, 0.1f, 3f, FishGrade.Blade, "A chain of hundreds of little lit bells on one thread, longer than a ship, that hangs in the glowing curtain by day.");
                case "Fish_Pit_Barreleye": return T(0.2f, 0.9f, 2.0f, 1, 3, false, 0f, 2f, FishGrade.Blade, "A dark fish with a clear dome of a head and green eyes inside it, stealing from the curtain's chains at night.");
                case "Fish_Pit_Coelacanth": return T(0.9f, 1.6f, 2.2f, 1, 2, false, 0.05f, 8f, FishGrade.Harpoon, "A white-spotted steel-blue fish with fins on fleshy stalks, older than the dinosaurs, over the brine lake by day.");
                case "Fish_Pit_GoblinShark": return T(1.6f, 2.6f, 3.6f, 1, 1, true, 0.8f, 12f, FishGrade.Harpoon, "A pink, blade-snouted shark whose jaws shoot out to snatch; it cruises the brine lake at night, divers included.");
                case "Fish_Pit_SeaPig": return T(0.2f, 0.8f, 0.6f, 3, 8, false, 0f, 2f, FishGrade.Blade, "A pink, legged sea cucumber with soft horns on its back that herds over the sponge cathedral's floor by day.");
                case "Fish_Pit_DeepAngler": return T(0.8f, 1.6f, 1.6f, 1, 1, true, 0.9f, 8f, FishGrade.Harpoon, "A dog-sized black angler, all needle teeth, waiting among the sponges at night behind a glowing lure; divers too.");
                case "Fish_Pit_GoliathGrouper": return T(1.6f, 2.4f, 1.8f, 1, 1, true, 0.3f, 16f, FishGrade.Harpoon, "A cow-sized brown-spotted fish that lives in the graveyard's wrecks, one to a wreck, and booms at visitors.");
                case "Fish_Pit_WreckWraith": return T(0.35f, 1.0f, 3.2f, 1, 3, false, 0.05f, 2f, FishGrade.Blade, "An ash-grey night bird that sits bolt upright on the broken masts by day, looking like a snapped spar, and sails out over the wrecks at night with eyes that shine cold blue.");
                case "Fish_Pit_SpermWhale": return T(4.4f, 5.6f, 3.4f, 1, 2, true, 0.2f, 28f, FishGrade.Harpoon, "A scarred grey whale with a battering-ram head that hunts the kraken's young in its garden by day.");
                case "Fish_Pit_ColossalSquid": return T(3.4f, 4.6f, 3.6f, 1, 1, true, 1.0f, 20f, FishGrade.Harpoon, "A red squid with plate-sized eyes and swivelling hooks that hunts the kraken's garden at night, divers too.");
                case "Fish_Pit_SeaOtter": return T(0.4f, 1.0f, 3.2f, 2, 5, false, 0.05f, 4f, FishGrade.Blade, "A pale-faced brown otter that breaks the pearl beds' clams on a stone on its chest by day, and keeps the pearls.");
                case "Fish_Pit_Oarfish": return T(1.6f, 3.0f, 1.8f, 1, 1, false, 0f, 10f, FishGrade.Harpoon, "A street-long silver ribbon of a fish with a red mane that hangs upright over the pearl beds at night.");
                case "Fish_Pit_Parrotfish": return T(0.3f, 1.0f, 2.6f, 2, 5, false, 0f, 3f, FishGrade.Blade, "A rainbow-banded fish with a white beak that bites the prism caves' crystal into sand, by day.");
                case "Fish_Pit_GlassSquid": return T(0.2f, 0.8f, 4.0f, 2, 4, false, 0.05f, 2f, FishGrade.Blade, "A rodent built like a little kangaroo, its fur so pale it looks spun from glass, that hops through the prism caves at night glowing pink, and freezes when a light finds it.");
                case "Fish_Pit_FeatherStar": return T(0.1f, 0.8f, 0.8f, 2, 5, false, 0f, 1f, FishGrade.Blade, "An orange star with ten feathered arms that rows over the fossil bed by day, among the stone ones of its kind.");
                case "Fish_Pit_Xiphactinus": return T(2.0f, 3.0f, 4.6f, 1, 1, true, 0.9f, 16f, FishGrade.Harpoon, "A boat-long silver fish with a fanged bulldog jaw from the age of the great reptiles; it hunts the fossil bed at night, divers too.");
                case "Fish_Pit_SeaAngel": return T(0.05f, 0.5f, 1.4f, 4, 9, false, 0f, 1f, FishGrade.Blade, "A tiny clear winged creature with a glowing orange heart that hangs over the fallen stars by day like sparks.");
                case "Fish_Pit_NebulaEel": return T(1.4f, 2.6f, 3.0f, 1, 1, true, 1.0f, 10.0f, FishGrade.Harpoon, "A ribbon worm, flat and violet and very long, lit like a constellation, that hunts among the fallen stars at night, divers too: it shoots out a sticky proboscis that wraps what it catches, and it is poisonous.");
                case "Fish_Pit_Pilotfish": return T(0.1f, 0.6f, 3.6f, 4, 9, false, 0f, 1f, FishGrade.Blade, "A small dark-banded fish that schools on the leviathan's road by day and swims just ahead of the leviathan's mouth.");
                case "Fish_Pit_SpiderCrab": return T(0.9f, 1.8f, 1.4f, 1, 3, false, 0.1f, 6f, FishGrade.Harpoon, "An orange crab with a helmet-sized body and legs longer than a person that cleans the leviathan's bones at night.");
                case "Fish_Pit_DustBear": return T(0.6f, 1.4f, 0.8f, 1, 3, false, 0.05f, 8f, FishGrade.Harpoon, "A plump sheep-sized eight-legged animal with a round mouth that ambles over the hollow moon's dust by day, very hard to kill.");
                case "Fish_Pit_Moonfish": return T(0.9f, 1.6f, 4.0f, 1, 2, false, 0f, 10f, FishGrade.Harpoon, "A round silver warm-blooded fish speckled like the moon, with red fins, rising over the hollow moon at night.");
                case "Fish_Pit_ToothCleaner": return T(0.05f, 0.5f, 2.0f, 3, 7, false, 0f, 1f, FishGrade.Blade, "A red-striped white shrimp that picks the black maw's teeth clean by day.");
                case "Fish_Pit_Viperfish": return T(0.4f, 1.2f, 3.0f, 1, 2, true, 0.9f, 4f, FishGrade.Harpoon, "A black fish with fangs too long for its mouth and blue belly lights that strikes from the maw's teeth at night, divers too.");
                case "Fish_Pit_SkyRay": return T(0.3f, 1.2f, 3.4f, 2, 4, false, 0.05f, 3f, FishGrade.Blade, "A slender sky-blue snake dotted white like little clouds, that flattens its whole body into a ribbon and glides over the drowned sky by day, rippling, from one cloud-bank to the next.");
                case "Fish_Pit_StormEel": return T(1.0f, 2.0f, 4.6f, 1, 2, true, 1.0f, 12f, FishGrade.Harpoon, "A lean feathered hunting dinosaur, storm-black barred with jagged yellow like lightning, with a raised sickle claw on each foot, that hunts the drowned sky at night in pairs, divers too.");
                case "Fish_Pit_Bloodworm": return T(1.2f, 2.2f, 1.6f, 1, 3, true, 0.2f, 10f, FishGrade.Harpoon, "A red leg-thick worm as long as a cart that slides in and out of the beating heart's floor by day.");
                case "Fish_Pit_HeartJelly": return T(0.15f, 0.75f, 2.6f, 2, 5, false, 0.05f, 1f, FishGrade.Blade, "A plump ground dove, grey-blue above and white beneath, with a bright red splash on its breast like a wound, that walks the beating heart at night in pairs and coos in time with the beat.");
                case "Fish_Pit_MarbleCrab": return T(0.15f, 0.7f, 3.4f, 2, 4, false, 0.05f, 2f, FishGrade.Blade, "A small pure-white tern with a big black eye that sits still on the drowned hall's statues by day, so white it is hard to tell from them, and lays its one egg balanced on a statue's open hand.");
                case "Fish_Pit_HallWarden": return T(2.2f, 3.4f, 3.6f, 1, 1, true, 1.0f, 18f, FishGrade.Harpoon, "A huge pig-like beast of the old world, stone-grey, with an enormous long head knobbed with bone and a mouth of heavy teeth, that lies among the drowned hall's statues like one by day and walks the hall at night, hunting divers.");
                case "Fish_Pit_PageLouse": return T(0.25f, 0.9f, 3.0f, 2, 5, false, 0.05f, 2f, FishGrade.Blade, "An arm-long, flat, silver-brown cockroach the colour of old paper and leather that eats the drowned library's books by day, from the spines in, for the paste.");
                case "Fish_Pit_InkSquid": return T(0.6f, 1.4f, 3.0f, 1, 3, false, 0.1f, 4f, FishGrade.Harpoon, "An ink-black squid that writes lines of unknown marks on the drowned library's floor at night.");
                case "Fish_Pit_PetalAngel": return T(0.05f, 0.5f, 1.8f, 3, 8, false, 0f, 1f, FishGrade.Blade, "A hoverfly as big as a sparrow, banded rose-pink and gold, with clear wings that hum, that hangs in the air in front of the glass garden's flowers by day and drinks from them like a bee.");
                case "Fish_Pit_ShardMantis": return T(0.4f, 1.2f, 4.2f, 1, 2, true, 0.7f, 6f, FishGrade.Blade, "A long slim lancetfish as clear as the glass flowers, with a tall sail of a back fin and a mouth of long glass fangs, that hides among the flowers at night; its bite goes through a diving suit's glass as if it were not there.");
                case "Fish_Pit_BrassCrab": return T(1.2f, 2.0f, 3.2f, 1, 3, false, 0.15f, 8f, FishGrade.Harpoon, "A tall black-and-white ostrich that walks the field of bells by day swallowing the brass off them, rivets, bolts and helmet fittings, to grind its food with; it clanks.");
                case "Fish_Pit_HelmetEel": return T(1.0f, 2.0f, 3.4f, 1, 2, true, 1.0f, 10f, FishGrade.Harpoon, "A giant water bug, a toe-biter as long as a leg, flat and brass-brown, that lives in the field of bells' sunken diving bells and comes out of their portholes at night to hunt divers, grabbing with its hooked forelegs and stabbing with its beak.");
                case "Fish_Pit_Featherfin": return T(0.2f, 0.7f, 3.4f, 4, 9, false, 0f, 2f, FishGrade.Blade, "A sky-blue flying fish that glides in flocks over the drowned sky's cloud floor by day.");
                case "Fish_Pit_RainJelly": return T(0.12f, 0.7f, 3.2f, 2, 6, false, 0.2f, 2f, FishGrade.Blade, "A jay-sized songbird, rain-grey with a black hood and wings and a pale blue sheen that shows at night, whose feathers are poison: brush against one and the skin burns and goes numb. Its flocks fill the drowned sky at night.");
                case "Fish_Pit_PulseCrab": return T(0.1f, 0.55f, 1.2f, 3, 7, false, 0.05f, 2f, FishGrade.Blade, "A glossy red-brown flea as big as a thumb, flattened from side to side, that sits still on the beating heart's floor and only leaps when the floor beats, all of them at once.");
                case "Fish_Pit_VeinEel": return T(0.7f, 1.6f, 1.8f, 1, 2, true, 0.9f, 9f, FishGrade.Harpoon, "A heavy beaded lizard, blue-black banded red, that comes up out of the beating heart's floor at night and goes for divers; its bite holds, and chews venom in.");
                case "Fish_Pit_MosaicFish": return T(0.1f, 0.55f, 2.4f, 3, 7, false, 0f, 1f, FishGrade.Blade, "A small round quail whose feathers are patterned in little squares of rust, cream, slate and ochre like a mosaic; coveys of them peck the drowned hall's floor clean by day.");
                case "Fish_Pit_PlinthOctopus": return T(0.6f, 1.5f, 3.2f, 1, 1, true, 0.8f, 7f, FishGrade.Harpoon, "A big silver-grey baboon with a cape of mane and a long pink muzzle that sits on the drowned hall's empty plinths at night as still as the old stone baboons carved there, and grabs divers who pass.");
                case "Fish_Pit_Quillfish": return T(0.1f, 0.5f, 2.4f, 3, 7, false, 0f, 2f, FishGrade.Blade, "A thin dark fish with a beak like a pen nib that trims the drowned library's pages by day.");
                case "Fish_Pit_ShelfMoray": return T(0.6f, 1.4f, 3.0f, 1, 2, true, 0.8f, 8f, FishGrade.Harpoon, "A paper-coloured pseudoscorpion, with no tail and no sting but long arms and venomous pincers, that hides behind the drowned library's books and comes out of the shelves at night to hunt.");
                case "Fish_Pit_GlassSnail": return T(0.3f, 0.7f, 1.2f, 1, 3, false, 0f, 2f, FishGrade.Blade, "A fat, flightless, owl-faced parrot, bottle-green like old glass, that walks the glass garden by day grazing the moss off the flowers, and walks up to divers to look at them.");
                case "Fish_Pit_Lighteater": return T(0.15f, 0.55f, 1.4f, 1, 3, false, 0.15f, 3f, FishGrade.Blade, "A shaggy black aye-aye with huge leathery ears and great round black eyes that goes through the glass garden at night tapping the glowing flowers with its long thin finger and drinking the light out of them.");
                case "Fish_Pit_RustStar": return T(1.0f, 1.8f, 2.2f, 1, 2, false, 0.05f, 6f, FishGrade.Harpoon, "A shy rust-red okapi with zebra stripes on its hind quarters that goes about the field of bells by day licking the rust off them with a long blue tongue.");
                case "Fish_Pit_BellRinger": return T(2.0f, 4.0f, 1.6f, 1, 1, false, 0.1f, 18f, FishGrade.Harpoon, "A huge bronze-green grouper that knocks on the field of bells with its head at night, so they ring.");
                case "Fish_Pit_Hatchetfish": return T(0.05f, 0.3f, 2.6f, 5, 12, false, 0f, 1f, FishGrade.Blade, "A mirror-silver hatchet-shaped fish with lights along its belly that hides it from below; shoals over the twilight shelf by day.");
                case "Fish_Pit_SixgillShark": return T(2.4f, 4.0f, 2.8f, 1, 1, true, 0.8f, 20f, FishGrade.Harpoon, "A big grey-brown six-gilled shark with green eyes that comes up onto the twilight shelf at night to feed, divers included.");
                case "Fish_Pit_PompeiiWorm": return T(0.05f, 0.3f, 0.6f, 3, 8, false, 0f, 1f, FishGrade.Blade, "A pale red-plumed worm that lives in a tube on the hot brine vents by day, with a living fleece on its back.");
                case "Fish_Pit_YetiCrab": return T(0.2f, 0.6f, 1.2f, 2, 6, false, 0.05f, 3f, FishGrade.Blade, "A white crab with long hairy arms that waves them over the brine vents at night to farm what grows in the hair.");
                case "Fish_Pit_Fangtooth": return T(0.1f, 0.4f, 1.8f, 1, 3, false, 0.3f, 1f, FishGrade.Blade, "A small black fish that is mostly head and teeth, drifting in the pressing dark by day; bites whatever brushes it.");
                case "Fish_Pit_Dragonfish": return T(0.3f, 1.0f, 3.6f, 1, 2, true, 0.7f, 3f, FishGrade.Harpoon, "A long scaleless black fish with a chin lure and red eye lights that hunts divers in the pressing dark at night.");
                case "Fish_Pit_BoneWorm": return T(0.02f, 0.2f, 0.3f, 4, 10, false, 0f, 1f, FishGrade.Blade, "Little red feathery worms that grow out of the bone choir's bones by day and dissolve them.");
                case "Fish_Pit_Chimaera": return T(0.4f, 1.2f, 2.0f, 1, 3, false, 0.4f, 4f, FishGrade.Harpoon, "A pale fish with huge green eyes and a whip tail that glides over the bone choir at night; its back spine is venomous.");
                case "Fish_Pit_Lookdown": return T(0.2f, 0.8f, 2.6f, 3, 8, false, 0f, 2f, FishGrade.Blade, "A tall, thin, mirror-silver fish that vanishes edge-on; shoals flicker over the mirror floor by day.");
                case "Fish_Pit_Reflection": return T(0.8f, 2.0f, 2.4f, 1, 1, true, 0.9f, 10f, FishGrade.Harpoon, "A broad flat frog with mirror-silver skin that buries itself in the mirror floor at night with only its eyes showing, and rises under divers who walk over it; it is mostly mouth.");
                case "Fish_Pit_Cookiecutter": return T(0.2f, 0.5f, 3.0f, 2, 5, false, 0.6f, 2f, FishGrade.Blade, "A small glowing-bellied shark that clamps onto something bigger and twists out a round plug of it, divers included.");
                case "Fish_Pit_VampireSquid": return T(0.1f, 0.5f, 1.4f, 1, 3, false, 0.05f, 2f, FishGrade.Blade, "A small red-black squid with a webbed cloak it turns inside out when frightened, lighting its arm tips; on the unbottom at night.");
                case "Fish_Pit_FireflySquid": return T(0.02f, 0.2f, 2.2f, 5, 14, false, 0f, 1f, FishGrade.Blade, "A finger-long squid covered in blue lights; the drowned garden sparkles with them at night.");
                case "Fish_Pit_Flashlightfish": return T(0.1f, 0.4f, 2.6f, 3, 9, false, 0f, 1f, FishGrade.Blade, "A small black fish with a lidded light under each eye; shoals blink among the glass forest's spires at night.");
                case "Fish_Pit_ClownTrigger": return T(0.3f, 1.0f, 2.4f, 1, 3, false, 0.5f, 3f, FishGrade.Blade, "A black triggerfish with white spots and an orange mouth that guards its patch of the blazing reef by day and bites.");
                case "Fish_Pit_BobbitWorm": return T(0.8f, 3.0f, 1.2f, 1, 1, true, 0.9f, 6f, FishGrade.Harpoon, "A worm two people long, buried in the reef's sand with its jaws up; at night it cuts what touches its feelers.");
                case "Fish_Pit_SergeantMajor": return T(0.05f, 0.3f, 2.8f, 4, 10, false, 0.2f, 1f, FishGrade.Blade, "A little yellow-and-silver fish with black bars that guards its eggs on the sunken city's walls by day.");
                case "Fish_Pit_SpanishDancer": return T(0.1f, 0.6f, 1.0f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A hand-sized red sea slug that dances up and down the sunken city's streets at night.");
                case "Fish_Pit_ManOWar": return T(0.2f, 0.8f, 0.6f, 1, 4, false, 0.4f, 1f, FishGrade.Blade, "A blue-purple floating colony trailing ship-long stinging threads across the jellyfish bloom by day.");
                case "Fish_Pit_Leatherback": return T(2.0f, 3.4f, 2.4f, 1, 1, false, 0.1f, 22f, FishGrade.Harpoon, "The biggest turtle, with a ridged leather back, that comes into the jellyfish bloom at night to eat the jellies, stings and all.");
                case "Fish_Pit_PumiceFish": return T(0.2f, 0.7f, 1.4f, 2, 5, false, 0.05f, 2f, FishGrade.Blade, "A rough grey puffer like pumice that floats over the lava gardens' hot cracks by day.");
                case "Fish_Pit_ObsidianRay": return T(1.0f, 2.2f, 2.8f, 1, 2, true, 0.8f, 10f, FishGrade.Harpoon, "A black glass ray with glowing orange cracks that glides over the lava gardens at night and slashes divers with its obsidian tail.");
                // layer one's new life (PitLayerOneLife.cs, 13 Dec)
                case "Fish_Pit_LettuceSlug": return T(0.12f, 0.6f, 0.5f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A sea slug frilled like a lettuce, that keeps the green of the weed it eats and lives on the light. It basks, and mends as it basks, and it will climb up onto a diver who stands still for long enough.");
                case "Fish_Pit_HairyFrogfish": return T(0.3f, 0.8f, 0.8f, 1, 1, false, 0.3f, 4f, FishGrade.Blade, "A shaggy lump of weed with a lure on its nose and a mouth that opens faster than anything else in the sea. A small fish that comes near it is swallowed whole.");
                case "Fish_Pit_SunflowerStar": return T(0.45f, 1.2f, 1.6f, 1, 2, false, 0.15f, 3f, FishGrade.Blade, "A sea star of twenty-four arms as wide as a cartwheel, that runs across the kelp cathedral's floor at night, and everything small and slow there runs from it. Hurt, it leaves an arm and goes.");
                case "Fish_Pit_Lumpsucker": return T(0.1f, 0.5f, 0.9f, 2, 4, false, 0f, 1f, FishGrade.Blade, "A round bumpy little fish with a sucker on its belly that sticks it fast to the ice, or to a diver's boot.");
                // layer two's new life (PitLayerTwoLife.cs, 13 Dec)
                case "Fish_Pit_PistolShrimp": return T(0.06f, 0.45f, 1.6f, 1, 3, false, 0.1f, 1f, FishGrade.Blade, "A thumb of a shrimp with one claw as big as the rest of it, that snaps it shut so fast the water boils; the crack knocks out the small fish round it.");
                case "Fish_Pit_CleanerShrimp": return T(0.05f, 0.45f, 1.4f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A yellow shrimp with a red-and-white stripe down its back that keeps a cleaning station in a doorway of the sunken city, and cleans the wounds of a diver who stands still for it.");
                case "Fish_Pit_GiantIsopod": return T(0.5f, 1.2f, 0.9f, 1, 2, false, 0.1f, 4f, FishGrade.Harpoon, "A woodlouse as long as a dog that comes out at night to eat what has died at the whale fall, and eats until it cannot move.");
                case "Fish_Pit_EmperorPenguin": return T(0.6f, 1.2f, 3.0f, 3, 6, false, 0.05f, 3f, FishGrade.Blade, "The biggest penguin, black and white with gold at its ears, that flies through the brinicle field's dark at night in a few, and huddles round a diver with the cold in them.");
                // layer five's new life (PitLayerFiveLife.cs)
                case "Fish_Pit_Daggertooth": return T(0.25f, 1.4f, 2.2f, 1, 2, false, 0.3f, 3f, FishGrade.Blade, "A long slim silver fish with no scales and one great fang standing up in its lower jaw, that comes out of the dark at a passing fish and bites a piece clean out of it.");
                case "Fish_Pit_Atolla": return T(0.3f, 1.4f, 0.6f, 1, 2, false, 0f, 1f, FishGrade.Blade, "A deep red crown jelly of the glowing curtain with a burglar alarm: when a hunter comes for it, a wheel of blue light runs round its rim, and something bigger comes to see.");
                case "Fish_Pit_Coffinfish": return T(0.35f, 1.3f, 0.8f, 1, 2, false, 0.05f, 2f, FishGrade.Blade, "A sea toad, round and boxy, pink and orange with yellow-green spots, that walks the brine lake's shore on its arm-like fins and blows itself up with water when anything comes to bite it.");
                case "Fish_Pit_Pyrosome": return T(0.6f, 2.0f, 0.4f, 1, 3, false, 0f, 1f, FishGrade.Harpoon, "A giant fire-body, kin to the censer pyrosome: a tube of jelly as long as a person, made of thousands of little animals, that lights up blue-green from end to end when it is touched, and the light goes on from one to the next.");
                // layer six's new life (PitLayerSixLife.cs)
                case "Fish_Pit_BlackDrum": return T(0.5f, 1.5f, 1.3f, 1, 3, false, 0.1f, 3f, FishGrade.Blade, "A deep-bodied fish of the bone choir, bronze barred with black, with a beard of barbels under its chin, that drums against its swim bladder at night; the choir hums along, and the hunters near it lose the will to bite.");
                case "Fish_Pit_Wreckfish": return T(0.6f, 1.6f, 1.4f, 1, 2, false, 0.2f, 4f, FishGrade.Harpoon, "A heavy grouper of the ship graveyard with a great underslung jaw, that grew up under the wrecks and knows where the good parts are, and leads a diver to them.");
                case "Fish_Pit_Cockeye": return T(0.3f, 1.4f, 1.7f, 1, 3, false, 0.05f, 2f, FishGrade.Blade, "A strawberry-red squid of the kraken's garden studded with lights, one eye huge and yellow and looking up, the other small; it flashes every light at once in the face of a hunter going for a diver.");
                case "Fish_Pit_PeaCrab": return T(0.04f, 0.45f, 1.0f, 2, 4, false, 0f, 1f, FishGrade.Blade, "A tiny soft pink crab that lives inside the pearl beds' giant clams and comes out at night with a seed pearl stolen from its host, and sometimes gives it away.");
                // layer seven's new life (PitLayerSevenLife.cs)
                case "Fish_Pit_Moony": return T(0.12f, 0.9f, 2.0f, 2, 5, false, 0f, 1f, FishGrade.Blade, "A silver moony: a diamond of a fish as bright as a mirror, with high sickle fins tipped yellow, that shoals over the mirror floor at night; a hunter going for a diver near it bites at its reflection instead, and cuts its own mouth on the floor.");
                case "Fish_Pit_CleanerWrasse": return T(0.03f, 0.55f, 1.6f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A finger-long cleaner wrasse of the prism caves whose back splits the light into every colour over a black stripe; it keeps a cleaning station, and a hurt diver who comes near has their wounds picked clean.");
                case "Fish_Pit_TullyMonster": return T(0.08f, 0.8f, 1.1f, 1, 2, false, 0f, 1f, FishGrade.Blade, "The Tully monster: a soft segmented thing with a trunk ending in a little toothed claw and a bar across its back with an eye at each end, known for ever from the stone of the fossil bed and never once alive; a diver who sees one learns something.");
                case "Fish_Pit_Stargazer": return T(0.4f, 1.2f, 0.7f, 1, 2, false, 0.15f, 3f, FishGrade.Blade, "A stout box-headed fish of the fallen stars speckled white like the sky, that buries itself in the star dust with only its upturned eyes showing; it lies on the star-iron, and when a diver comes near it bursts out and leaves the iron uncovered.");
                // the stratum's new life, I (PitStratumLife.cs)
                case "Fish_Pit_TorchUsher": return T(0.08f, 0.6f, 2.2f, 2, 4, false, 0f, 1f, FishGrade.Blade, "An usher of the drowned cinema: a black splitfin flashlight fish with a torch of light under each eye that it shutters on and off along the rows; its torch finds whatever lies hidden near it.");
                case "Fish_Pit_Weatherfish": return T(0.1f, 0.8f, 1.2f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A long brown weatherfish of the drowned watermill, a loach with barbels round its mouth, that lives in the meal on the flagstones and hoovers it up, and the muck with it.");
                case "Fish_Pit_Ponyfish": return T(0.05f, 0.55f, 2.0f, 2, 5, false, 0f, 1f, FishGrade.Blade, "A little silver ponyfish of the drowned lighthouse that shows the light inside it through a window in its side, in flashes like the lamp; it flashes when a hunter goes for a diver, and the diver sees it coming.");
                case "Fish_Pit_BarberShrimp": return T(0.04f, 0.5f, 1.6f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A barber shrimp of the drowned barber's shop: a cleaner shrimp striped red and white like the pole outside the door, with long white feelers it waves to say the chair is free. It picks a diver's cuts clean.");
                case "Fish_Pit_SeaSquirt": return T(0.06f, 0.6f, 0.4f, 2, 4, false, 0f, 1f, FishGrade.Blade, "A cluster of sea squirts in the drowned chemist's shop, clear as its stoppered jars, each with two siphons for stoppers, glowing faintly the colours of the carboys. They draw the water through them, and the poison out of a diver who stands near.");
                case "Fish_Pit_PaperNautilus": return T(0.1f, 0.7f, 1.4f, 1, 2, false, 0f, 1f, FishGrade.Blade, "A paper nautilus of the drowned library: an argonaut, an octopus riding in a shell it makes itself, thin as paper, white and ribbed, and written on in lines in a script nobody can read. A diver who reads it learns something anyway.");
                case "Fish_Pit_Drumfish": return T(0.25f, 0.9f, 1.6f, 1, 3, false, 0f, 2f, FishGrade.Blade, "A drumfish of the drowned bandstand: a silver-grey croaker that drums with the muscles of its swim bladder, a deep regular thump, in time with the band that is not there. Divers near it are cheered.");
                case "Fish_Pit_RinkSkate": return T(0.2f, 0.8f, 2.4f, 1, 2, false, 0f, 1f, FishGrade.Blade, "A skate of the drowned roller rink: a thornback, a flat brown diamond the colour of the rink's maple with a row of thorns down its tail like a laced boot's hooks, that glides round the boards without seeming to move. A diver who watches it glides too.");
                case "Fish_Pit_ProvingPuffer": return T(0.12f, 0.7f, 1.0f, 1, 2, false, 0f, 1f, FishGrade.Blade, "A proving puffer of the drowned bakery: a pufferfish with a golden-brown crust scored across the top like a loaf, that swells slowly as it warms by the ovens and sheds warm crumbs a hungry diver can pick at.");
                case "Fish_Pit_EscapementCrab": return T(0.1f, 0.6f, 1.0f, 1, 3, false, 0f, 2f, FishGrade.Blade, "An escapement crab of the drowned clockworks: a brass-shelled crab that rocks its claws in turn like the anchor of an escapement, tick, tock, slow and even. A tired diver near it breathes in time and rests.");
                case "Fish_Pit_ValveClam": return T(0.08f, 0.5f, 0.2f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A valve clam of the beating heart: a red clam as big as two hands that opens and shuts in time with the layer's beat. A diver who has lost blood finds their heart falling into the beat beside it.");
                case "Fish_Pit_ShantyMidshipman": return T(0.15f, 0.7f, 1.2f, 1, 2, false, 0.1f, 2f, FishGrade.Blade, "A midshipman of the drowned boatyard: a toadfish with rows of little lights down its belly like the brass buttons of a midshipman's coat, that sits under the slips and hums one long low note for hours. Divers near it keep time to the hum, and their hands work together better for an hour.");
                case "Fish_Pit_RoseShrimp": return T(0.02f, 0.5f, 1.4f, 3, 6, false, 0f, 1f, FishGrade.Blade, "A cloud of rose shrimp, brine shrimp of the salt cathedral: little rose-pink shrimp with leafy legs and stalked eyes, the only thing that lives in water so salt. They go over an infected wound and pick it clean.");
                case "Fish_Pit_WheelOctopus": return T(0.15f, 0.8f, 1.2f, 1, 2, false, 0f, 2f, FishGrade.Blade, "An octopus of the drowned pottery: the colour of wet red clay, streaked with slip, that throws little pots at the kick wheels at night, four arms on the pot and the rest on the wheel. A diver who watches learns something of the turn.");
                case "Fish_Pit_ShagreenDogfish": return T(0.3f, 0.9f, 2.6f, 1, 3, false, 0.2f, 3f, FishGrade.Blade, "A dogfish of the drowned smithy: a little spotted catshark whose skin is as rough as a file, the shagreen smiths finished hilts with. It rubs itself along whatever a diver holds, and a worn blade comes away keener.");
                case "Fish_Pit_SpiceDragonet": return T(0.06f, 0.6f, 1.0f, 1, 2, false, 0f, 1f, FishGrade.Blade, "A spice dragonet of the drowned kitchen: a little mandarin dragonet patterned in swirls of orange and blue like the paper of a spice tin, that picks through the scraps under the stoves. A diver who watches what it takes and what it leaves learns something of seasoning.");
                case "Fish_Pit_VigilPinecone": return T(0.08f, 0.6f, 0.8f, 1, 2, false, 0f, 1f, FishGrade.Blade, "A pinecone fish of the drowned hall: armoured in heavy yellow plates edged in black, with a little light at each corner of its jaw, that hangs before the statues of the divers in the dark as if keeping a vigil. A diver who stops with it takes heart.");
                case "Fish_Pit_SemaphoreCuttle": return T(0.2f, 0.8f, 1.6f, 1, 2, false, 0.1f, 2f, FishGrade.Blade, "A semaphore cuttle of the drowned station: a cuttlefish that holds two arms up like the arms of a signal and rolls bands of black and white down its back. A creature closing on a diver near it is held still by the passing cloud.");
                case "Fish_Pit_LengthsMackerel": return T(0.1f, 0.7f, 3.0f, 3, 6, false, 0f, 1f, FishGrade.Blade, "A shoal of lengths mackerel of the drowned lido: green-blue backs barred in black like the lane ropes, swimming lengths of the empty pools in the dark and turning at the tiles. A diver who falls in beside them keeps their pace for an hour.");
                case "Fish_Pit_BellSpider": return T(0.04f, 0.3f, 1.2f, 1, 1, false, 0f, 1f, FishGrade.Blade, "A bell spider of the field of bells: a diving bell spider, brown, its belly furred silver with air, that keeps a bubble of air strung in its web inside a fallen bell. A diver may take a breath from it.");
                case "Fish_Pit_OrchardArcher": return T(0.15f, 0.8f, 2.4f, 2, 4, false, 0f, 1f, FishGrade.Blade, "An orchard archerfish of the egg orchard: silver, deep and flat, blotched black along the back, that spits jets of water up into the egg trees and knocks the ripe eggs down.");
                case "Fish_Pit_WardLeech": return T(0.05f, 0.4f, 0.8f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A ward leech of the drowned cottage hospital: a medicinal leech, olive with rust-red stripes, out of the dispensary's leech jar, that comes at night to a diver's bruises and draws them.");
                case "Fish_Pit_HoneyguideGoby": return T(0.05f, 0.4f, 1.6f, 1, 2, false, 0f, 1f, FishGrade.Blade, "A honeyguide goby of the drowned apiary: a big-eyed amber goby patterned in gold hexagons like comb, that chatters a diver after it to a comb of honey, and waits for the wax.");
                case "Fish_Pit_DoctorFish": return T(0.03f, 0.3f, 1.4f, 3, 8, false, 0f, 1f, FishGrade.Blade, "A shoal of doctor fish of the drowned bathhouse: little grey garras with sucker mouths, the fish of the old spas, that come up into the hot pools by day and nibble a bather all over.");
                case "Fish_Pit_CellarOlm": return T(0.08f, 0.5f, 0.6f, 1, 2, false, 0f, 1f, FishGrade.Blade, "A cellar olm of the drowned brewery: a blind white salamander, long and thin as a finger, pink-gilled, that has felt its way over every cask in the cellar and knows the sound ones.");
                case "Fish_Pit_CourtingSeahorse": return T(0.04f, 0.3f, 0.6f, 2, 2, false, 0f, 1f, FishGrade.Blade, "A pair of courting seahorses of the drowned ballroom, tails twined, that dance round each other under the chandeliers every night, changing colour together.");
                case "Fish_Pit_NeonGoby": return T(0.02f, 0.3f, 1.2f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A neon goby of the drowned launderette: a little black cleaner goby with an electric blue stripe nose to tail, that keeps a cleaning station on top of a machine and picks over anything that comes to it.");
                case "Fish_Pit_CanalCrayfish": return T(0.1f, 0.6f, 1.0f, 1, 3, false, 0.05f, 2f, FishGrade.Blade, "A canal crayfish of the drowned lock: a big signal crayfish, blue-grey with red under its claws, that lives in the chinks of the lock walls and picks over what falls in off the boats.");
                case "Fish_Pit_Milkfish": return T(0.4f, 1.0f, 2.8f, 1, 3, false, 0f, 3f, FishGrade.Harpoon, "A milkfish of the drowned dairy: long and silver, small-mouthed, deep-forked in the tail, that has learned which milk pans on the slate shelves are still sweet.");
                case "Fish_Pit_OperatorOctopus": return T(0.15f, 0.6f, 1.4f, 1, 1, false, 0.05f, 2f, FishGrade.Blade, "An operator octopus of the drowned exchange: a small brown octopus that sits on a switchboard stool with a cord in every arm, plugging and unplugging all night.");
                case "Fish_Pit_DivingBeetle": return T(0.03f, 0.4f, 1.6f, 1, 2, false, 0.02f, 1f, FishGrade.Blade, "A diving beetle of the drowned garage: a great water beetle, black-green with a yellow rim to its wing-cases, that carries its own air under them and noses about the inspection pit.");
                case "Fish_Pit_BottleOctopus": return T(0.1f, 0.5f, 1.2f, 1, 1, false, 0.05f, 1f, FishGrade.Blade, "A bottle octopus of the sea's post office: a little octopus living in a green glass bottle, as the coconut octopus lives in a shell, with a letter rolled up in the bottle behind it.");
                case "Fish_Pit_StarryFlounder": return T(0.4f, 1.0f, 1.0f, 1, 2, false, 0f, 2f, FishGrade.Harpoon, "A starry flounder of the drowned planetarium: flat, dark, spotted white like a night sky, its fins barred orange and black; the spots are the dome's stars.");
                case "Fish_Pit_LeafSlug": return T(0.02f, 0.3f, 0.4f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A leaf slug of the drowned greenhouse: a sea slug as green as lettuce and shaped like a leaf, that keeps the green of what it eats alive in its skin and lives on the light.");
                case "Fish_Pit_PumpCucumber": return T(0.3f, 0.8f, 0.3f, 1, 2, false, 0f, 2f, FishGrade.Blade, "A pump cucumber of the drowned fire station: a great brick-red sea cucumber that draws water in at one end and jets it out at the other, and puts out fires.");
                case "Fish_Pit_CushionStar": return T(0.15f, 0.6f, 0.2f, 1, 2, false, 0f, 1f, FishGrade.Blade, "A cushion star of the drowned hotel: a pin-cushion sea star, plump and soft as a pillow, orange-red under a pale net; a tired diver who leans on it is rested.");
                case "Fish_Pit_SeaPen": return T(0.05f, 0.4f, 0.1f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A sea pen of the drowned printworks: a colony like a feathered quill stood up in the floor, whose leaves light blue-green one after another when touched, as if writing in the dark.");
                case "Fish_Pit_Ropefish": return T(0.2f, 0.7f, 1.6f, 1, 2, false, 0f, 2f, FishGrade.Blade, "A ropefish of the drowned ropewalk: a reedfish, long, thin and olive as an old rope, that picks the rotten rope apart for the worms and leaves the good fibre.");
                case "Fish_Pit_DecoratorCrab": return T(0.1f, 0.5f, 0.8f, 1, 2, false, 0.05f, 2f, FishGrade.Blade, "A decorator crab of the drowned pawnshop, its shell dressed all over in pawned rings, chains and watch-cases; now and then something drops off.");
                case "Fish_Pit_Archerfish": return T(0.12f, 0.5f, 1.8f, 1, 3, false, 0f, 2f, FishGrade.Blade, "An archerfish of the upturned aquarium, silver with black bars, that spits a jet of water at the lamps behind the glass and never misses; a diver who watches it learns something of aim.");
                case "Fish_Pit_HarlequinShrimp": return T(0.04f, 0.3f, 1.0f, 1, 2, false, 0f, 1f, FishGrade.Blade, "A harlequin shrimp of the drowned theatre: white, spotted blue edged with pink, with flat claws like painted fans, that dances in the one light on the empty stage.");
                case "Fish_Pit_BalloonPuffer": return T(0.15f, 0.6f, 1.0f, 1, 2, false, 0.05f, 2f, FishGrade.Blade, "A balloon puffer of the drowned fairground, that blows itself up round and spiny as a fairground balloon and bobs among the stalls knocking prizes off the shelves.");
                case "Fish_Pit_CandyCrab": return T(0.05f, 0.35f, 0.8f, 1, 2, false, 0f, 1f, FishGrade.Blade, "A candy crab of the drowned ice-cream parlour, pink and white and dotted like a sugared almond, that lives under the counter glass among the tubs and brings a hungry diver a scoop.");
                case "Fish_Pit_StargazerSquid": return T(0.03f, 0.25f, 0.8f, 1, 2, false, 0f, 1f, FishGrade.Blade, "A stargazer squid of the drowned observatory, a finger long and studded with blue lights, that copies the stars in the floor under it with its own lights, one sky after another.");
                case "Fish_Pit_BroodSeahorse": return T(0.03f, 0.3f, 0.8f, 1, 2, false, 0f, 1f, FishGrade.Blade, "A seahorse father of the drowned nursery, ochre, his brood pouch round and full, who hooks his tail over a cradle rail and rocks while his children come out of him in a spill of fry.");
                case "Fish_Pit_RulerFish": return T(0.1f, 0.5f, 1.4f, 1, 3, false, 0f, 2f, FishGrade.Blade, "A ruler fish of the drowned school: a cornetfish as straight as a ruler, its back marked off in even ticks, that lies along the desks; a diver who measures by it cuts true.");
                case "Fish_Pit_FlyingGurnard": return T(0.12f, 0.55f, 1.6f, 1, 3, false, 0f, 2f, FishGrade.Blade, "A flying gurnard of the drowned pigeon loft, that spreads its blue-spotted wing fins like a pigeon and walks the floor on its feelers, turning over the grit for the race rings of the birds that never came home.");
                case "Fish_Pit_Pinfish": return T(0.1f, 0.5f, 1.6f, 2, 5, false, 0f, 2f, FishGrade.Blade, "A pinfish of the drowned bowling alley, silver striped blue and yellow, that stands on its tail with nine others in a triangle where the pins should be, scatters when anything is bowled at it, and stands up again.");
                case "Fish_Pit_ThimbleHermit": return T(0.03f, 0.25f, 0.8f, 1, 2, false, 0f, 1f, FishGrade.Blade, "A hermit crab of the lost property office living in a silver thimble off the shelves, that goes through the lost property in the dark and brings a diver something out of it now and then.");
                case "Fish_Pit_PerformingWalrus": return T(0.6f, 1.6f, 3.0f, 1, 1, false, 0.1f, 6f, FishGrade.Blade, "A walrus calf of the drowned menagerie, wrinkled and whiskered, that does its whole act for anyone who stops, the ball on the nose, the clap, the roll, the bow.");
                case "Fish_Pit_WindowLobster": return T(0.3f, 1.0f, 1.2f, 1, 2, false, 0f, 3f, FishGrade.Blade, "A blue lobster of the drowned department store, the colour of its best silk, that poses in the display windows among the mannequins as if it were the thing for sale.");
                case "Fish_Pit_LensSnail": return T(0.04f, 0.5f, 0.3f, 1, 2, false, 0f, 1f, FishGrade.Blade, "A snail of the open eye whose shell is a clear lens of living glass, the coil of its body ringed brown and gold beneath it like an iris; looked through, the far side of the eye comes up sharp as near.");
                case "Fish_Pit_Weathercock": return T(0.2f, 0.9f, 1.4f, 1, 1, false, 0.1f, 3f, FishGrade.Blade, "A gilt fish of the drowned weather station shaped like the cockerel on a vane, red comb and sickle tail, that turns on the roof to face the current and crows when it changes.");
                case "Fish_Pit_ModellerOctopus": return T(0.1f, 0.7f, 1.2f, 1, 1, false, 0f, 2f, FishGrade.Blade, "A small octopus of the drowned waxworks, the cream of fresh wax, that works in the dark at the back pressing faces out of the soft wax with a loop tool, and sometimes the face is yours.");
                case "Fish_Pit_PincushionUrchin": return T(0.05f, 0.5f, 0.3f, 1, 3, false, 0f, 2f, FishGrade.Blade, "An urchin of the drowned tailor's shop like a red velvet pincushion stuck all over with dressmaker's pins, that climbs onto divers and pins and tacks whatever they have torn.");
                case "Fish_Pit_ClockworkTurtle": return T(0.05f, 0.6f, 0.4f, 1, 2, false, 0f, 1f, FishGrade.Blade, "A tin wind-up turtle of the drowned toyshop, its shell lithographed red and gold and green and the brass key standing out of its back, that has run down and waits for somebody to wind it.");
                case "Fish_Pit_PortraitPuffer": return T(0.15f, 0.8f, 0.6f, 1, 1, false, 0.1f, 3f, FishGrade.Blade, "A pufferfish of the drowned studio that puffs itself round and sits in the velvet chair in front of the cameras, quite still, as if for its portrait.");
                case "Fish_Pit_Bonnethead": return T(0.5f, 1.3f, 2.6f, 1, 2, false, 0.2f, 6f, FishGrade.Blade, "A bonnethead, the smallest hammerhead, its head a rounded shovel, that knocks it on the mayor's desk in the drowned town hall like a gavel until the chamber is quiet.");
                case "Fish_Pit_WishKoi": return T(0.2f, 1.0f, 1.2f, 1, 1, false, 0f, 2f, FishGrade.Blade, "A golden koi of the wishing floor, red-gold and white with fins like trailing silk, that noses among the coins for the ones with wishes on them, and now and then grants one.");
                case "Fish_Pit_Velella": return T(0.02f, 0.5f, 0.4f, 2, 6, false, 0f, 1f, FishGrade.Blade, "A by-the-wind sailor of the upside-down sea, a blue float ringed like a target with a stiff clear sail set across it, drifting wherever the wind sends it; half of them sail left of the wind and half right.");
                case "Fish_Pit_MurmurSprat": return T(0.03f, 0.5f, 2.4f, 4, 9, false, 0f, 1f, FishGrade.Blade, "A slim silver sprat of the drowned sky, blue-green on the back, that wheels with ten thousand others like starlings at dusk.");
                case "Fish_Pit_Clingfish": return T(0.03f, 0.4f, 0.8f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A little red clingfish of the kelp cathedral, flat-headed and spotted pale, that sticks by the sucking disc on its belly to rocks, to kelp, and now and then to the back of a diver's hand.");
                case "Fish_Pit_EiderDuck": return T(0.2f, 0.9f, 1.6f, 1, 3, false, 0f, 2f, FishGrade.Blade, "A drake eider from the nests on the aurora's shore, white and black with a soft green nape, that settles against cold divers and warms them through its down.");
                case "Fish_Pit_WeddellSeal": return T(1.2f, 2.2f, 2.6f, 1, 2, false, 0.05f, 10f, FishGrade.Harpoon, "A plump dappled grey seal of the brinicle field that keeps its breathing holes open by sawing at the ice with its teeth, and sings under the ice in long falling trills.");
                case "Fish_Pit_EagleRay": return T(0.6f, 1.6f, 3.6f, 1, 2, false, 0.1f, 6f, FishGrade.Harpoon, "A spotted eagle ray of the pearl beds, inky blue rung with white, that beats its wings on the sand to blow out the clams and digs them up with its duck-bill snout.");
                case "Fish_Pit_OrangeRoughy": return T(0.15f, 0.8f, 1.2f, 1, 3, false, 0.05f, 3f, FishGrade.Blade, "A deep red fish of the twilight shelf with a great bony head and huge eyes that may be a hundred and fifty years old, and hangs almost still in the cold.");
                case "Fish_Pit_SpongeCrab": return T(0.05f, 0.4f, 0.6f, 1, 2, false, 0.05f, 2f, FishGrade.Blade, "A hairy little brown crab of the sponge cathedral that wears a lump of glass sponge over its back like a hat, held on with its last two legs.");
                case "Fish_Pit_BobtailSquid": return T(0.03f, 0.4f, 1.0f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A thumb-sized squid of the drowned garden, round and pink and freckled, with fins like ears, that hides from below by shining a soft blue light out of its belly.");
                case "Fish_Pit_BasketStar": return T(0.05f, 0.9f, 0.2f, 1, 1, false, 0f, 1f, FishGrade.Blade, "A basket star of the blazing reef that opens at night into a net of five arms forked into hundreds of curling tendrils, a yard across.");
                case "Fish_Pit_Hammerhead": return T(1.4f, 2.4f, 3.4f, 1, 3, false, 0.15f, 12f, FishGrade.Harpoon, "A scalloped hammerhead of the lava gardens, bronze-grey, that sweeps its wide head over the sand by the vents to feel for what is buried.");
                case "Fish_Pit_WreckLobster": return T(0.3f, 0.9f, 0.8f, 1, 1, false, 0.15f, 5f, FishGrade.Blade, "A European lobster of the ship graveyard, blue-black speckled cream, with a crusher claw and a cutter, out of its hole in a hull at dark.");
                case "Fish_Pit_PolarCod": return T(0.03f, 0.5f, 1.4f, 3, 7, false, 0f, 1f, FishGrade.Blade, "Small brown-and-silver cod of the ice grotto that live packed into the cracks of the ice, shoals of them, and turn silver all at once in a lamp.");
                case "Fish_Pit_BoneFlower": return T(0.03f, 0.7f, 0.05f, 1, 1, false, 0f, 1f, FishGrade.Blade, "Bone-eating worms of the whale fall, red feathery plumes on pale stalks, rooted in the whale's bones and dissolving them with acid.");
                case "Fish_Pit_PetroleumFly": return T(0.01f, 0.4f, 0.8f, 1, 3, false, 0f, 0.5f, FishGrade.Blade, "A small glossy black fly of the tar pits, the one insect that lives in crude oil, walking about on the tar without sticking.");
                case "Fish_Pit_GiantTubeworm": return T(0.1f, 1.2f, 0.05f, 1, 1, false, 0f, 1f, FishGrade.Blade, "A clump of giant tubeworms round a vent of the sulphur springs, white tubes taller than a man with blood-red plumes out of the top.");
                case "Fish_Pit_SeaButterfly": return T(0.02f, 0.3f, 1.0f, 2, 5, false, 0f, 0.5f, FishGrade.Blade, "A sea butterfly of the glass forest: a snail no bigger than a lentil with a shell of clear glass, that rows itself up through the cold at dark on two wings where its foot should be.");
                case "Fish_Pit_QueueLobster": return T(0.25f, 0.9f, 0.9f, 3, 6, false, 0.1f, 4f, FishGrade.Blade, "A spiny lobster of the sunken city, tan and brown with two thick spiny horns and no great claws, that walks the streets by night in a queue, a feeler on the one in front.");
                case "Fish_Pit_SalpChain": return T(0.04f, 0.6f, 0.4f, 1, 2, false, 0f, 1f, FishGrade.Blade, "A chain of salps of the jellyfish bloom: clear barrels joined end to end, each with a gut like an orange coal, rising at dark like a string of lanterns.");
                case "Fish_Pit_HorseshoeCrab": return T(0.3f, 0.8f, 0.5f, 1, 2, false, 0.05f, 4f, FishGrade.Blade, "A horseshoe crab of the amber trench, older than the amber: a domed olive shield, a spined plate, a spike of a tail, and blood that is blue.");
                case "Fish_Pit_SandDollar": return T(0.03f, 0.6f, 0.05f, 2, 5, false, 0f, 0.5f, FishGrade.Blade, "A sand dollar of the bone choir: a flat round urchin furred purple-brown with a five-petalled flower on its back, that stands on edge in rows in the bone sand.");
                case "Fish_Pit_Cutlassfish": return T(0.4f, 1.2f, 2.2f, 1, 3, false, 0.15f, 5f, FishGrade.Blade, "A cutlassfish of the mirror floor, a ribbon of a fish the colour of a new knife with fangs and no tail fin, that hangs head up like a blade on its point and strikes from it.");
                case "Fish_Pit_Bristlemouth": return T(0.01f, 0.3f, 1.2f, 4, 9, false, 0f, 0.5f, FishGrade.Blade, "A bristlemouth of the glowing curtain, a finger-long dark fish with a mouth of fine bristles and a row of little lights down its belly; there are more of them than of anything.");
                case "Fish_Pit_FrilledShark": return T(0.8f, 1.6f, 1.6f, 1, 1, false, 0.2f, 8f, FishGrade.Harpoon, "A frilled shark of the fossil bed, eel-long and brown, with six frilled gill slits and three hundred trident teeth, unchanged since the slabs it swims over were mud.");
                case "Fish_Pit_VentShrimp": return T(0.03f, 0.4f, 1.2f, 4, 9, false, 0f, 0.5f, FishGrade.Blade, "A swarm of vent shrimp on the black chimneys, pale pink-white, with no eyes on stalks but a wide pale-orange patch on each back that sees the vents' heat as light.");
                case "Fish_Pit_BigfinSquid": return T(0.5f, 1.2f, 1.0f, 1, 1, false, 0.1f, 4f, FishGrade.Blade, "A bigfin squid of the pressing dark, a small red mantle with fins like ears and arms that bend down at the elbow and trail in threads further than the lamp reaches.");
                case "Fish_Pit_GiantAmphipod": return T(0.15f, 0.5f, 1.4f, 2, 4, false, 0.05f, 2f, FishGrade.Blade, "A supergiant amphipod of the unbottom, a pale curled sandhopper as long as a forearm that comes to whatever has stopped moving and picks it clean.");
                case "Fish_Pit_SuckerOctopus": return T(0.08f, 0.5f, 1.2f, 1, 1, false, 0f, 1.5f, FishGrade.Blade, "A glowing sucker octopus of the kraken's garden, a little red-violet jelly of an octopus with a web between its arms where every sucker is a blue-green light.");
                case "Fish_Pit_WhaleLouse": return T(0.06f, 0.4f, 1.0f, 2, 5, false, 0f, 1f, FishGrade.Blade, "A whale louse of the leviathan's road, a flat pale amphipod as big as a hand with hooks for feet, dropped off whatever wore the road.");
                case "Fish_Pit_FlyingFish": return T(0.08f, 0.6f, 3.2f, 3, 7, false, 0f, 1f, FishGrade.Blade, "A shoal of flying fish in the drowned sky, slim, blue-backed and silver, that spread great clear wing-fins and glide over the white floor like swallows.");
                case "Fish_Pit_HeartUrchin": return T(0.05f, 0.3f, 0.4f, 1, 4, false, 0f, 0.5f, FishGrade.Blade, "A heart urchin of the beating heart, a sea potato shaped like a heart and furred rose-brown, that burrows in the warm red floor and pulses with it.");
                case "Fish_Pit_Stonefish": return T(0.3f, 0.6f, 0.6f, 1, 1, false, 0.1f, 4f, FishGrade.Blade, "A stonefish of the drowned hall, a warted weedy lump of grey-green stone with a frowning mouth and venom spines, lying at the statues' feet.");
                case "Fish_Pit_SeaToad": return T(0.2f, 0.5f, 0.5f, 1, 1, false, 0.05f, 2f, FishGrade.Blade, "A sea toad of the brine lake, a round pink-orange anglerfish that walks the shore on fins like little hands and blows itself up with brine when startled.");
                case "Fish_Pit_SeaSapphire": return T(0.02f, 0.3f, 1.6f, 3, 8, false, 0f, 0.3f, FishGrade.Blade, "A cloud of sea sapphires in the prism, copepods as small as grains of rice whose crystal backs flash blue, gold and violet, and at one angle vanish.");
                case "Fish_Pit_SeaFirefly": return T(0.02f, 0.3f, 1.8f, 5, 12, false, 0f, 0.3f, FishGrade.Blade, "A cloud of sea fireflies in starfall, little seed-shrimp in shells like split beans that squirt puffs of blue light behind them as they go.");
                case "Fish_Pit_Flounder": return T(0.25f, 0.6f, 0.8f, 1, 1, false, 0f, 1.5f, FishGrade.Blade, "A peacock flounder of the hollow, flat on the moonlit sand with both eyes on top, dappled with pale blue rings like the moonlight round it.");
                case "Fish_Pit_Midshipman": return T(0.2f, 0.7f, 0.8f, 1, 2, false, 0.05f, 2f, FishGrade.Blade, "A midshipman of the field of bells, a toadfish with rows of lights down its belly like a uniform's buttons, that hums all day and sets the bells humming.");
                case "Fish_Pit_SeaMouse": return T(0.06f, 0.5f, 0.3f, 1, 2, false, 0f, 0.5f, FishGrade.Blade, "A sea mouse of the lost property office, a fat bristle worm furred grey like a lost mitten, its sides shining green and gold.");
                case "Fish_Pit_FlashlightFish": return T(0.04f, 0.4f, 2.0f, 2, 6, false, 0f, 0.5f, FishGrade.Blade, "A flashlight fish of the drowned theatre, small and dark with a lamp under each eye it shutters on and off, working the spotlights.");
                case "Fish_Pit_Wentletrap": return T(0.03f, 0.4f, 0.2f, 1, 3, false, 0f, 0.5f, FishGrade.Blade, "A wentletrap of the drowned clockworks, a white snail whose tall shell is wound in ribs as even as if it were turned on a lathe.");
                case "Fish_Pit_PelicanEel": return T(0.4f, 1.0f, 1.0f, 1, 1, false, 0.05f, 2f, FishGrade.Blade, "A pelican eel of the black maw, a thin black eel that is nearly all mouth, a loose jaw and a pouch as big as a sack, with a pink light at the end of its whip of a tail.");
                case "Fish_Pit_TelescopeOctopus": return T(0.06f, 0.4f, 0.8f, 1, 1, false, 0f, 1f, FishGrade.Blade, "A telescope octopus of the drowned library, a little octopus of clear jelly with a gold gut and its eyes up on tubes like opera glasses, that reads.");
                case "Fish_Pit_CockatooSquid": return T(0.1f, 0.5f, 1.2f, 1, 2, false, 0f, 1f, FishGrade.Blade, "A cockatoo squid of the glass garden, a clear glass barrel of a squid dotted rust-red, its arms raised over its head in a crest.");
                case "Fish_Pit_Bloodbelly": return T(0.04f, 0.4f, 0.6f, 1, 3, false, 0f, 0.5f, FishGrade.Blade, "A bloodbelly comb jelly of the egg orchard, a lobed helmet of clear jelly with a blood-red gut, rainbows running down its eight rows of combs.");
                case "Fish_Pit_Lanternshark": return T(0.3f, 0.7f, 1.4f, 1, 2, false, 0.05f, 1.5f, FishGrade.Blade, "A lanternshark of the drowned lighthouse, a little dark shark with a belly lit in rows of blue lights, that goes round and round the stairs as the beam went round.");
                case "Fish_Pit_Needlefish": return T(0.15f, 0.6f, 2.6f, 1, 3, false, 0.05f, 1.5f, FishGrade.Blade, "A needlefish of the drowned lido, a long thin silver fish with a beak of needle teeth, that dives off the top board without a splash.");
                case "Fish_Pit_WatchmanGoby": return T(0.04f, 0.4f, 0.8f, 1, 2, false, 0f, 0.5f, FishGrade.Blade, "A watchman goby of the drowned cinema, a stout yellow goby flecked blue that sits up at the end of a row with a blind shrimp and shows divers to their seats.");
                case "Fish_Pit_Cowfish": return T(0.08f, 0.5f, 0.5f, 1, 2, false, 0f, 1f, FishGrade.Blade, "A cowfish of the drowned toyshop, a yellow box of a fish plated in hexagons with horns at both ends, paddling along the shelves among the toys.");
                case "Fish_Pit_Butterfish": return T(0.12f, 0.5f, 1.2f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A butterfish of the drowned kitchen, a round flat fish the colour of butter going to silver, that settles at night where the butter was kept.");
                case "Fish_Pit_Cardinalfish": return T(0.04f, 0.4f, 0.8f, 2, 4, false, 0f, 0.5f, FishGrade.Blade, "A cardinalfish of the salt cathedral, a little rose-red fish with great dark eyes that hangs in the nave in rows at night, the fathers with their mouths full of eggs.");
                case "Fish_Pit_Goldfish": return T(0.1f, 0.5f, 0.7f, 1, 2, false, 0f, 1f, FishGrade.Blade, "A goldfish of the wishing floor, a fancy red-gold goldfish with a white saddle and a double tail like a dress, come up out of the coins as if it had been wished for.");
                case "Fish_Pit_Axolotl": return T(0.15f, 0.5f, 0.5f, 1, 2, false, 0f, 1f, FishGrade.Blade, "An axolotl of the upturned aquarium, a pale pink salamander that never grew up, with feathery red gills and a smile, that grows back whatever it loses.");
                case "Fish_Pit_Opah": return T(0.3f, 1.2f, 1.0f, 1, 1, false, 0f, 1.5f, FishGrade.Blade, "An opah of the drowned observatory, a round flat moon of a fish, steel-blue going rose and spotted white, that turns slowly under the dome like the moon through its phases.");
                case "Fish_Pit_CarrierShell": return T(0.05f, 0.4f, 0.2f, 1, 2, false, 0f, 0.5f, FishGrade.Blade, "A carrier shell of the sea's post office, a snail that cements shells, pebbles and stamps onto its own shell until it looks like a parcel.");
                case "Fish_Pit_Lionfish": return T(0.12f, 0.5f, 0.6f, 1, 2, false, 0.1f, 2f, FishGrade.Blade, "A lionfish of the drowned department store, banded red and cream with venomous feathered spines fanned like a boa, hanging in the shop windows among the mannequins.");
                case "Fish_Pit_Pipefish": return T(0.03f, 0.4f, 0.6f, 2, 2, false, 0f, 0.5f, FishGrade.Blade, "A pipefish of the drowned ballroom, a long thin fish in rings of bone, banded gold and brown, that dances upright in pairs across the sprung floor.");
                case "Fish_Pit_BubbleEye": return T(0.1f, 0.5f, 0.6f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A bubble-eye of the drowned bathhouse, a fancy goldfish with no back fin, its eyes turned up to the ceiling and a soft sac of water under each.");
                case "Fish_Pit_PyjamaShark": return T(0.35f, 0.8f, 1.4f, 1, 2, false, 0f, 1.5f, FishGrade.Blade, "A pyjama shark of the drowned nursery, a slim little catshark striped nose to tail like a child's pyjamas, that curls up with its tail over its eyes.");
                case "Fish_Pit_Seamoth": return T(0.03f, 0.4f, 0.6f, 1, 2, false, 0f, 0.5f, FishGrade.Blade, "A seamoth of the drowned planetarium, a small flat armoured fish with a long snout and two great wing fins, spread like the winged horse in the stars.");
                case "Fish_Pit_BiscuitStar": return T(0.08f, 0.5f, 0.2f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A biscuit star of the drowned bakery, a thick five-sided sea star the colour of a biscuit, that creeps into the ovens where they are still warm.");
                case "Fish_Pit_Croaker": return T(0.6f, 0.9f, 1.4f, 1, 3, false, 0f, 2f, FishGrade.Blade, "A croaker of the drowned telephone exchange, a deep-bellied silver-bronze drum fish that sits in the switchboards and croaks into the old receivers.");
                case "Fish_Pit_ConeSnail": return T(0.05f, 0.4f, 0.3f, 1, 2, false, 0f, 0.5f, FishGrade.Blade, "A cone snail of the drowned chemist's, a cone of a shell patterned like cloth, that hunts with a harpoon of venom that is also a medicine.");
                case "Fish_Pit_SeaHare": return T(0.2f, 0.6f, 0.4f, 1, 2, false, 0f, 1f, FishGrade.Blade, "A sea hare of the drowned printworks, a soft sea slug with ears like a hare's, that lets out clouds of purple ink over the type.");
                case "Fish_Pit_Firefish": return T(0.03f, 0.4f, 1.6f, 1, 3, false, 0f, 0.5f, FishGrade.Blade, "A firefish of the drowned fire station, a slim little dart goby going from lemon to flame, with one long spine stood up on its back like a pole.");
                case "Fish_Pit_SleeperSkate": return T(0.8f, 1.4f, 0.4f, 1, 2, false, 0f, 2.5f, FishGrade.Blade, "A sleeper skate of the drowned railway station, a long flat skate the brown of a creosoted sleeper, that lies across the rails and rocks to the rhythm of a train.");
                case "Fish_Pit_VioletSnail": return T(0.02f, 0.3f, 0.6f, 1, 3, false, 0f, 0.4f, FishGrade.Blade, "A violet snail of the drowned launderette, a thin purple snail that floats upside down under a raft of soap bubbles and lets out a purple dye.");
                case "Fish_Pit_Schoolmaster": return T(0.5f, 0.9f, 1.3f, 1, 2, false, 0f, 1.8f, FishGrade.Blade, "A schoolmaster of the drowned school, a grey-brown snapper with yellow edges to its fins and a stern eye, that patrols the rows of desks at night.");
                case "Fish_Pit_SeaGooseberry": return T(0.01f, 0.3f, 0.5f, 1, 4, false, 0f, 0.3f, FishGrade.Blade, "A sea gooseberry of the drowned greenhouse, a little round comb jelly clear as a gooseberry, rainbows rippling down its eight rows, that picks greenfly off the vines.");
                case "Fish_Pit_SodaShrimp": return T(0.03f, 0.35f, 0.9f, 2, 5, false, 0f, 0.3f, FishGrade.Blade, "A soda shrimp of the drowned ice-cream parlour, a little curled shrimp striped red and white like a soda straw, that sits in the soda fountain's taps and fizzes.");
                case "Fish_Pit_Blobfish": return T(0.2f, 0.7f, 0.25f, 1, 2, false, 0f, 0.5f, FishGrade.Blade, "A blobfish of the drowned waxworks, a soft pink blob of a fish whose face has run down like a wax figure's, that sits among the figures with exactly their look.");
                case "Fish_Pit_MagpieWrasse": return T(0.15f, 0.6f, 1.2f, 1, 3, false, 0f, 0.8f, FishGrade.Blade, "A magpie wrasse of the drowned pawnshop, a wrasse pied black and white with a blue-green sheen, that picks bright things off the shelves and carries them about in its lips.");
                case "Fish_Pit_NurseShark": return T(1.2f, 1.8f, 0.6f, 1, 1, false, 0f, 3f, FishGrade.Harpoon, "A nurse shark of the drowned cottage hospital, a tawny, slow, gentle shark with two barbels at its nostrils, that goes from bed to bed down the wards.");
                case "Fish_Pit_Bannerfish": return T(0.15f, 0.6f, 1f, 1, 3, false, 0f, 0.8f, FishGrade.Blade, "A bannerfish of the drowned town hall, a deep disc of a fish banded black and white, its first dorsal spine drawn out into a long white banner, that leads processions round the council chamber.");
                case "Fish_Pit_PotterAngel": return T(0.08f, 0.5f, 1.1f, 1, 3, false, 0f, 0.6f, FishGrade.Blade, "A potter's angelfish of the drowned pottery, a little round angelfish fired orange and crazed all over with fine blue lines like a glaze, that noses along the shelves of pots.");
                case "Fish_Pit_Blacksmith": return T(0.12f, 0.6f, 1.2f, 2, 5, false, 0f, 0.7f, FishGrade.Blade, "A blacksmith of the drowned smithy, a sooty slate-black damselfish spotted with black like scale off hot iron, with an ember-orange eye, that taps along the anvil.");
                case "Fish_Pit_BargeHorse": return T(0.3f, 0.8f, 0.9f, 1, 2, false, 0f, 1.5f, FishGrade.Blade, "A barge horse of the drowned canal lock, a stocky brown seahorse with a pale blaze, brass discs hung on its neck like horse brasses and a frayed tow line trailing, that plods the towpath up and down the locks.");
                case "Fish_Pit_Tumbler": return T(0.08f, 0.5f, 1.6f, 2, 4, false, 0f, 0.8f, FishGrade.Blade, "A tumbler of the drowned pigeon loft, a little slate-blue fish with an iridescent green and violet throat and a ring on one fin, that swims up off the roof and turns over and over backwards on the way down.");
                case "Fish_Pit_Pupilfish": return T(0.15f, 0.6f, 1f, 1, 2, false, 0f, 1f, FishGrade.Blade, "A pupilfish of the open eye, a round black fish ringed gold and brown exactly like an iris, that hangs in the water looking at things until they look back.");
                case "Fish_Pit_FortuneJelly": return T(0.02f, 0.3f, 0.5f, 1, 1, false, 0.1f, 0.6f, FishGrade.Blade, "A fortune-teller of the drowned fairground, a hooded violet jelly fringed with gold like a booth's curtain, a little glass ball lit inside its bell, that drifts between the dark stalls at night.");
                case "Fish_Pit_FeejeeMermaid": return T(0.25f, 0.8f, 0.9f, 1, 1, false, 0.1f, 1.5f, FishGrade.Blade, "A feejee mermaid of the drowned menagerie, a shrivelled grinning monkey's top half sewn to a fish's back half with big black stitches, that swims at night, though it should not be able to.");
                case "Fish_Pit_SafelightShrimp": return T(0.02f, 0.3f, 1.2f, 2, 5, false, 0f, 0.3f, FishGrade.Blade, "A safelight shrimp of the drowned photographer's studio, a little shrimp glowing the deep red of a darkroom safelight, that hangs over the developing trays at night.");
                case "Fish_Pit_TurndownRay": return T(0.4f, 0.9f, 1f, 1, 2, false, 0f, 2f, FishGrade.Blade, "A turndown ray of the drowned grand hotel, a white ray with one corner folded back like a turned-down sheet and a foil-wrapped mint on its back, that goes from room to room at night.");
                case "Fish_Pit_RailPipefish": return T(0.03f, 0.4f, 0.8f, 1, 3, false, 0f, 0.4f, FishGrade.Blade, "A rail pipefish of the drowned roller rink, long and thin and pink, that clings to the rink's rail by its tail all night waiting to be asked.");
                case "Fish_Pit_UpfallJelly": return T(0.02f, 0.3f, 0.6f, 1, 2, false, 0.1f, 0.5f, FishGrade.Blade, "An upfall jelly of the upside-down sea, a little white jelly with a tail of light, that falls upward through the dark at night like a shooting star let go of.");
                case "Fish_Pit_Razorfish": return T(0.1f, 0.5f, 1.3f, 2, 4, false, 0f, 0.5f, FishGrade.Blade, "A razorfish of the drowned barber's shop, long and flat and silver with a black spine, hinged at the middle, that opens and shuts like a cut-throat razor.");
                case "Fish_Pit_DarningEel": return T(0.15f, 0.6f, 1.1f, 1, 2, false, 0f, 0.7f, FishGrade.Blade, "A darning eel of the drowned tailor's shop, thin and grey with an eye at the tail end like a needle's, that goes in and out of things at night trailing a thread.");
                case "Fish_Pit_NocturneCarp": return T(0.6f, 1f, 0.7f, 1, 2, false, 0f, 1.6f, FishGrade.Blade, "A nocturne carp of the drowned bandstand, big and slow and dark gold with barbels like a bandmaster's moustache, that hangs over the empty bandstand at night.");
                case "Fish_Pit_PinsetterCrab": return T(0.15f, 0.6f, 1f, 1, 3, false, 0f, 0.6f, FishGrade.Blade, "A pinsetter crab of the drowned bowling alley, squat and white and striped red round the middle like a pin, that sets the pins up again at night, ten at a time.");
                case "Fish_Pit_ForecastFlounder": return T(0.5f, 1f, 0.8f, 1, 2, false, 0f, 1.4f, FishGrade.Blade, "A forecast flounder of the drowned weather station, big and flat and grey, the sea areas of the shipping forecast drawn on its back in fine dark lines, every one named.");
                case "Fish_Pit_OilCanPuffer": return T(0.12f, 0.5f, 0.9f, 1, 2, false, 0f, 0.6f, FishGrade.Blade, "An oil-can puffer of the drowned motor garage, round and tin-grey with a long thin spout of a snout, that squirts a drop of oil into anything that squeaks.");
                case "Fish_Pit_CaulkingEel": return T(0.18f, 0.6f, 1.1f, 1, 2, false, 0f, 0.8f, FishGrade.Blade, "A caulking eel of the drowned boatyard, thin and tarry, that runs along the seams of the half-built boat pressing oakum into them with its snout.");
                case "Fish_Pit_MillstoneRay": return T(0.5f, 1f, 0.8f, 1, 2, false, 0f, 1.6f, FishGrade.Blade, "A millstone ray of the drowned watermill, round and grey and grooved from the middle out like a millstone, that lies on the bedstone at night and turns.");
                case "Fish_Pit_CreamSkimmer": return T(0.12f, 0.5f, 1.1f, 1, 3, false, 0f, 0.6f, FishGrade.Blade, "A cream skimmer of the drowned dairy, flat and pale with a lower jaw like a skimming ladle, that skims the cream off the milk pans at night.");
                case "Fish_Pit_SplicingEel": return T(0.2f, 0.7f, 1f, 1, 2, false, 0f, 0.9f, FishGrade.Blade, "A splicing eel of the drowned ropewalk, long and laid up in three strands like a rope, that walks backwards down the ropewalk at night paying out yarn.");
                case "Fish_Pit_TopiaryPuffer": return T(0.3f, 0.8f, 0.6f, 1, 3, false, 0f, 1.2f, FishGrade.Blade, "A topiary puffer of the drowned garden, a pufferfish blown up round whose spines have grown over with weed and been clipped by the current into a neat green ball.");
                case "Fish_Pit_ContrailSwift": return T(0.06f, 0.4f, 1.6f, 2, 4, false, 0f, 0.4f, FishGrade.Blade, "A contrail swift of the drowned sky, slim and slate-blue with sickle fins swept back like a swift's wings, that screams past drawing two white trails.");
                case "Fish_Pit_UdderJelly": return T(0.1f, 0.5f, 0.5f, 1, 2, false, 0f, 0.5f, FishGrade.Blade, "An udder jelly of the drowned dairy, a pale pink bell with four soft teats hanging from it where the tentacles should be, a drop of milk at each.");
                case "Fish_Pit_CatchlightMinnow": return T(0.03f, 0.3f, 1.5f, 3, 6, false, 0f, 0.2f, FishGrade.Blade, "A catchlight minnow of the open eye, slim and silver with one hard white glint on its flank like the light in an eye, that never stops in one place.");
                case "Fish_Pit_NurseGoby": return T(0.02f, 0.2f, 1.2f, 2, 4, false, 0f, 0.15f, FishGrade.Blade, "A nurse goby of the blazing reef, a little goby striped electric blue and black that keeps a cleaning station on the coral and comes out to clean whatever stops by, wounds included.");
                case "Fish_Pit_DresserCrab": return T(0.6f, 1.2f, 0.6f, 1, 2, false, 0f, 1.0f, FishGrade.Blade, "A dresser crab of the kelp cathedral, a long-legged spider crab that cuts strips of kelp and sews them onto the hooks of its own shell till it is dressed head to foot in gold.");
                case "Fish_Pit_ClearbloodFish": return T(0.4f, 0.9f, 0.9f, 1, 3, false, 0f, 0.8f, FishGrade.Blade, "A clearblood fish of the ice grotto, an icefish with no red in its blood at all, so white and clear that every vessel and the beating heart show through its skin.");
                case "Fish_Pit_GlasswingButterfly": return T(0.08f, 0.4f, 1.0f, 2, 4, false, 0f, 0.3f, FishGrade.Blade, "A glasswing butterfly of the glass forest, a butterflyfish whose fins are as clear as a glasswing butterfly's wings, edged in black, with a false eye on each.");
                case "Fish_Pit_MudlarkCrab": return T(0.05f, 0.35f, 1.0f, 2, 4, false, 0f, 0.2f, FishGrade.Blade, "A mudlark crab of the sunken city, a little grey crab that sifts the gutters and drains for anything bright and carries it about.");
                case "Fish_Pit_CarrionAmphipod": return T(0.1f, 0.6f, 1.2f, 1, 2, false, 0f, 0.3f, FishGrade.Blade, "A swarm of carrion amphipods at the whale fall, pale and each no bigger than a grain of rice, that strips anything dead to the bone in an hour.");
                case "Fish_Pit_SalmonShark": return T(0.6f, 1.3f, 2.0f, 1, 2, false, 0f, 3f, FishGrade.Harpoon, "A salmon shark of the brinicle field, a stout little shark that keeps its own blood warm in the coldest water there is.");
                case "Fish_Pit_Spookfish": return T(0.05f, 0.35f, 1.0f, 2, 4, false, 0f, 0.2f, FishGrade.Blade, "A spookfish of the twilight shelf, a little dark fish whose eyes have mirrors in them that gather the faint light from below.");
                case "Fish_Pit_VenusGirdle": return T(0.05f, 0.4f, 0.8f, 1, 3, false, 0f, 0.2f, FishGrade.Blade, "A Venus's girdle of the jellyfish bloom, a comb jelly a yard long and thin as a ribbon, with rainbows running down its edges.");
                case "Fish_Pit_SeaLily": return T(0.1f, 0.5f, 0.3f, 1, 3, false, 0f, 0.3f, FishGrade.Blade, "A sea lily of the amber trench, a crinoid on a long jointed stalk with feathered arms, the same shape as the ones in the trench's stone.");
                case "Fish_Pit_BeardedSeal": return T(1.2f, 2.0f, 1.4f, 1, 1, false, 0f, 6f, FishGrade.Harpoon, "A bearded seal of the aurora shelf, big and grey with a wonderful moustache, that sings a long falling trill under the ice.");
                case "Fish_Pit_Ratfish": return T(0.3f, 1.1f, 1.2f, 1, 2, false, 0.1f, 2f, FishGrade.Blade, "A ratfish of the fallen stars, a chimaera, silver and brown with green cat's eyes, a venom spine and tooth plates like a rabbit's that grind the crust off the starstones.");
                case "Fish_Pit_TripodFish": return T(0.2f, 1.0f, 0.8f, 1, 2, false, 0f, 1f, FishGrade.Blade, "A tripod fish of the hollow moon, pale, that stands on the dust on three long fin rays facing the current and does not move.");
                case "Fish_Pit_SabretoothFish": return T(0.1f, 0.7f, 2.0f, 1, 2, true, 0.5f, 2f, FishGrade.Blade, "A sabretooth fish of the black maw, small and dark with fangs too long for its face, that swallows what it can and some things it can't.");
                case "Fish_Pit_SulphurEel": return T(0.1f, 0.7f, 1.2f, 1, 2, false, 0f, 0.5f, FishGrade.Blade, "A sulphur eel of the springs, little and as yellow as the crust it lives in, warm to the touch, that likes to be stroked.");
                case "Fish_Pit_SilverDollar": return T(0.08f, 0.5f, 1.4f, 2, 4, false, 0f, 0.3f, FishGrade.Blade, "A silver dollar of the mirror floor, a round flat fish so silver that its sides are mirrors.");
                case "Fish_Pit_Nudibranch": return T(0.03f, 0.35f, 0.3f, 1, 3, false, 0f, 0.1f, FishGrade.Blade, "A nudibranch of the sponge gardens, a sea slug striped violet and gold with a frill of gills, that eats the poisonous sponges and keeps their poison.");
                case "Fish_Pit_Abalone": return T(0.06f, 0.4f, 0.2f, 1, 3, false, 0f, 0.2f, FishGrade.Blade, "An abalone of the pearl beds, a sea snail with one great ear-shaped shell, rough outside and all mother of pearl within.");
                case "Fish_Pit_ChoirPipefish": return T(0.04f, 0.4f, 0.4f, 1, 3, false, 0f, 0.1f, FishGrade.Blade, "A choir pipefish of the bone choir, as white as the bone sand and thin as a reed, that hangs upright among the white stones and hums the note the layer hums.");
                case "Fish_Pit_Pelagothuria": return T(0.15f, 0.6f, 0.8f, 1, 2, false, 0f, 0.3f, FishGrade.Blade, "A pelagothuria of the unbottom, a swimming sea cucumber clear as a jelly and rose inside, with a webbed veil round its mouth that it opens to drift down from floor to floor.");
                case "Fish_Pit_Argonaut": return T(0.1f, 0.6f, 1.2f, 1, 2, false, 0f, 0.3f, FishGrade.Blade, "An argonaut of the kraken's garden, a little octopus who makes herself a shell out of nothing, white and fluted and thin as paper, and lives in it.");
                case "Fish_Pit_ScalyfootSnail": return T(0.08f, 0.5f, 0.2f, 1, 3, false, 0f, 0.2f, FishGrade.Blade, "A scaly-foot snail of the lava gardens, the size of a fist, its foot armoured in overlapping scales of iron and its shell plated in iron, black and shining, grown out of the boiling water of the cracks.");
                case "Fish_Pit_SeepMussel": return T(0.05f, 0.3f, 0.1f, 2, 5, false, 0f, 0.1f, FishGrade.Blade, "A seep mussel of the tar pits, growing in beds on the black tar, with something in its gills that eats oil; it filters the water round it clear.");
                case "Fish_Pit_Osedax": return T(0.02f, 0.2f, 0.2f, 2, 5, false, 0f, 0.1f, FishGrade.Blade, "An osedax of the leviathan's road, a bone-eating worm: a little red plume like a flower growing out of a bone, its roots down inside the bone, dissolving it.");
                case "Fish_Pit_SinusRay": return T(0.15f, 0.8f, 1.0f, 1, 2, false, 0f, 0.3f, FishGrade.Blade, "A sinus ray of the beating heart, a little electric ray as red as the floor that lies in the heart's wall and gives off the spark that sets the beat.");
                case "Fish_Pit_FriezeWrasse": return T(0.05f, 0.3f, 0.6f, 2, 4, false, 0f, 0.1f, FishGrade.Blade, "A frieze wrasse of the drowned hall, a slim blue cleaner fish with a black stripe and a mosaic pattern down its back, that keeps a station at the foot of a column and picks clean whatever comes to it.");
                case "Fish_Pit_CatalogueBlenny": return T(0.04f, 0.2f, 0.4f, 2, 5, false, 0f, 0.1f, FishGrade.Blade, "A catalogue blenny of the drowned library, a little blenny with feathered eyebrows that lives in the drawers of the card catalogue, one to a drawer, looking out.");
                case "Fish_Pit_GlassComb": return T(0.03f, 0.2f, 0.3f, 1, 3, false, 0f, 0.05f, FishGrade.Blade, "A glass comb of the glass garden, a comb jelly as clear as the flowers, with eight rows of combs down its sides that run with rainbows when it swims.");
                case "Fish_Pit_BellDrum": return T(0.3f, 1.2f, 0.8f, 1, 2, false, 0f, 0.6f, FishGrade.Blade, "A bell drum of the field of bells, a big silver drum fish the size of a dog that lives under the old diving bells and drums with its swim bladder until the bell rings like a gong.");
                case "Fish_Pit_CandlingGoby": return T(0.04f, 0.25f, 0.4f, 2, 4, false, 0f, 0.1f, FishGrade.Blade, "A candling goby of the egg orchard, a pale pink sand goby spotted orange with its eyes on top of its head, that carries an egg from the trees in its mouth and holds it up to the light.");
                case "Fish_Pit_Halfbeak": return T(0.06f, 0.35f, 0.9f, 3, 6, false, 0f, 0.1f, FishGrade.Blade, "A halfbeak of the upside-down sea, a long thin silver fish whose lower jaw runs out into a beak tipped red, that skips along the surface like a thrown stone.");
                case "Fish_Pit_LatticeFlounder": return T(0.2f, 0.8f, 0.3f, 1, 2, false, 0f, 0.3f, FishGrade.Blade, "A lattice flounder of the drowned kitchen, a flatfish crusted gold and brown in a criss-cross like the top of a pie, that lies on the oven trays with both its eyes up.");
                case "Fish_Pit_SaltPuffer": return T(0.12f, 0.6f, 0.3f, 1, 2, false, 0.1f, 0.3f, FishGrade.Blade, "A salt puffer of the salt cathedral, a round rose puffer crusted with little cubes of salt, that blows itself up when startled and sheds its crust in a shower.");
                case "Fish_Pit_PrismGoby": return T(0.03f, 0.3f, 1.0f, 2, 4, false, 0f, 0.1f, FishGrade.Blade, "A prism goby of the prism caves, the size of a finger, its body as clear as the crystal, that splits the light that comes through it into colours.");
                case "Fish_Pit_Whipnose": return T(0.15f, 0.9f, 1.0f, 1, 2, false, 0.1f, 1f, FishGrade.Blade, "A whipnose of the pressing dark, an anglerfish that swims upside down and trails a lure four times its length along the floor with a little blue light at the end.");
                case "Fish_Pit_Tubeshoulder": return T(0.08f, 0.5f, 1.6f, 1, 3, false, 0f, 0.3f, FishGrade.Blade, "A tubeshoulder of the curtain, a little dark fish with a tube on each shoulder that squirts a cloud of blue light at anything that comes for it.");
                case "Fish_Pit_CuskEel": return T(0.3f, 1.2f, 0.9f, 1, 2, false, 0f, 1f, FishGrade.Blade, "A cusk eel of the brine lake, pale and soft and eel-shaped with a beard of feelers, that burrows head first into the salt mud.");
                case "Fish_Pit_Eurypterid": return T(0.5f, 1.3f, 0.9f, 1, 2, true, 0.4f, 4f, FishGrade.Harpoon, "A sea scorpion of the fossil bed, a eurypterid as long as an arm, armoured, older than the fish, with two broad paddles to dig with and a spike of a tail.");
                case "Fish_Pit_Wolffish": return T(0.6f, 1.5f, 1.1f, 1, 1, true, 0.4f, 5f, FishGrade.Harpoon, "A wolffish of the ship graveyard, long and grey with a face like an old dog's and crushing teeth, that bites the barnacle crust off the wrecks.");
                case "Fish_Pit_VentMussel": return T(0.03f, 0.25f, 0.4f, 2, 4, false, 0f, 0.15f, FishGrade.Blade, "A clump of vent mussels of the brine vents, long and brown, fat and orange inside, fed by the bacteria in their gills.");
                case "Fish_Pit_SmokerFish": return T(0.08f, 0.4f, 0.9f, 1, 2, false, 0f, 0.5f, FishGrade.Blade, "A smoker fish of the drowned apiary, small and round like a beekeeper's smoker, bellows-sided, a thread of cool white smoke from its spout.");
                case "Fish_Pit_Barrelfish": return T(0.8f, 1.2f, 0.7f, 1, 2, false, 0f, 2f, FishGrade.Blade, "A barrelfish of the drowned brewery, a stout dark brown perch banded paler like a cask's staves, that lives in the empty barrels and fits them exactly.");
                case "Fish_Pit_GlassCatfish": return T(0.03f, 0.5f, 1.8f, 3, 7, false, 0f, 1f, FishGrade.Blade, "A shoal of glass catfish in the glass garden, each as clear as the garden's glass with only its bones showing; a diver in among them is lost to a hunter.");
                // layer eight's new life (PitLayerEightLife.cs)
                case "Fish_Pit_Snailfish": return T(0.1f, 0.8f, 0.8f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A soft pink snailfish of the unbottom, half see-through, with a tadpole's head and no scales, that lives under a weight of water that would crush anything with bones and moves through it slowly and unbothered; a tired diver who watches one rests.");
                case "Fish_Pit_BaskingShark": return T(3.2f, 4.6f, 1.2f, 1, 1, false, 0f, 3f, FishGrade.Harpoon, "A basking shark as long as a boat that eats nothing bigger than shrimp and swims the leviathan's road at night with its great white mouth open; a diver who catches its fin is carried along.");
                case "Fish_Pit_CirclePuffer": return T(0.06f, 0.55f, 1.0f, 1, 2, false, 0.05f, 1f, FishGrade.Blade, "A small white-spotted pufferfish of the hollow moon that sculpts the grey dust into great ridged circles for a mate, the most perfect things down there; a diver who finds one stops and looks.");
                case "Fish_Pit_Mouthbrooder": return T(0.03f, 0.5f, 1.5f, 2, 5, false, 0f, 1f, FishGrade.Blade, "A little red cardinalfish of the black maw that keeps its eggs in its mouth until they hatch; it spits a mouthful of roe to a hungry diver.");
                // layer four's new life (PitLayerFourLife.cs)
                case "Fish_Pit_SarcasticFringehead": return T(0.05f, 0.6f, 1.5f, 1, 2, false, 0.6f, 2f, FishGrade.Blade, "A fish no longer than a finger that lives in an empty shell by the brine vents and comes out at whatever comes near with a mouth like a flowerpot, wider than its whole body, frilled yellow inside.");
                case "Fish_Pit_MarineIguana": return T(0.3f, 1.3f, 1.3f, 1, 3, false, 0.05f, 2f, FishGrade.Blade, "A black lizard the colour of cooled lava that basks on the lava gardens' warm rock and dives for the weed on it, and sneezes the salt of the weed out of its nose.");
                case "Fish_Pit_Hagfish": return T(0.15f, 1.1f, 1.2f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A pink-grey thing like an eel with no jaws, that lives in the bones round the tar and eats the dead from the inside, and chokes whatever bites it in a bucket of slime.");
                case "Fish_Pit_TorpedoRay": return T(0.6f, 1.8f, 1.2f, 1, 1, false, 0.1f, 4f, FishGrade.Harpoon, "A round soft ray the colour of sulphur mud that lies buried in the sulphur springs at night and stuns its prey with electricity; it numbs a diver who steps beside it.");
                // layer three's new life (PitLayerThreeLife.cs)
                case "Fish_Pit_DumboOctopus": return T(0.08f, 0.6f, 1.0f, 1, 2, false, 0f, 1f, FishGrade.Blade, "A soft pale-pink octopus the size of a fist that flies on two fins like ears, drawn to a diver's lamp on the twilight shelf at night; it may settle on a still diver's helmet.");
                case "Fish_Pit_BlanketOctopus": return T(0.25f, 1.6f, 1.6f, 1, 1, false, 0.1f, 2f, FishGrade.Blade, "A female octopus trailing a cape of violet and blue many times her length, that tears the arms off the bloom's stinging jellies and lashes hunters with them.");
                case "Fish_Pit_Placodus": return T(0.9f, 2.0f, 1.4f, 1, 2, false, 0.2f, 8f, FishGrade.Harpoon, "A stout reptile from the oldest seas with paddle legs and a mouth paved with flat teeth like cobbles, that crushes the amber sea's shelled things by day.");
                case "Fish_Pit_Narwhal": return T(1.6f, 3.0f, 2.0f, 2, 4, false, 0.1f, 10f, FishGrade.Harpoon, "A grey-spotted whale with one long spiral tusk that swims the aurora by day in a pod, and drives the tusk into a hunter that goes for one of its own, or for a diver.");
                case "Fish_Pit_Garibaldi": return T(0.2f, 0.7f, 2.4f, 1, 3, false, 0.25f, 2f, FishGrade.Blade, "A pure bright orange fish that farms a patch of the kelp cathedral's floor by day and chases everything off it.");
                case "Fish_Pit_HornShark": return T(0.5f, 1.2f, 1.8f, 1, 2, false, 0.15f, 5f, FishGrade.Harpoon, "A small brown spotted shark with horns on its fins that comes out in the kelp cathedral at night to crack shells.");
                case "Fish_Pit_Orthocone": return T(1.6f, 3.4f, 1.6f, 1, 1, false, 0.3f, 14f, FishGrade.Harpoon, "A squid in a straight rust-coloured shell longer than a boat, from the seas before fish; it drifts through the amber trench by day.");
                case "Fish_Pit_Liopleurodon": return T(2.8f, 4.2f, 3.8f, 1, 1, true, 1.0f, 26f, FishGrade.Harpoon, "A crocodile-headed sea reptile with four paddles that hunts the amber trench at night, divers too.");
                case "Fish_Pit_SpikeSalmon": return T(1.2f, 2.0f, 3.0f, 1, 2, false, 0.2f, 10f, FishGrade.Harpoon, "A person-long salmon from long ago with tusk-like spike teeth, digging in the tar pits' gravel by day.");
                case "Fish_Pit_PitchLamprey": return T(0.3f, 1.0f, 3.2f, 1, 3, true, 0.7f, 3f, FishGrade.Blade, "A black jawless lamprey that comes out of the tar pits at night and fastens onto anything warm, divers too.");
                case "Fish_Pit_HarpSeal": return T(0.8f, 1.4f, 2.8f, 2, 5, false, 0.05f, 10f, FishGrade.Harpoon, "A silver-grey seal with a black harp mark that hauls out on the ice grotto's ledges by day, pups and all.");
                case "Fish_Pit_SnowCrab": return T(0.2f, 0.8f, 1.2f, 4, 10, false, 0.05f, 4f, FishGrade.Blade, "A long-legged pale orange crab that walks across the ice grotto's floor in thousands at night.");
                case "Fish_Pit_Icefish": return T(0.3f, 1.0f, 1.8f, 2, 5, false, 0.1f, 3f, FishGrade.Blade, "A pale see-through fish with a crocodile snout and clear blood that lies on the brinicle field's salt by day.");
                case "Fish_Pit_GiantSeaSpider": return T(0.3f, 1.2f, 1.0f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A table-wide pale sea spider whose gut runs down its legs; it picks over the brinicle field at night.");
                case "Fish_Pit_Bowhead": return T(3.6f, 5.0f, 1.6f, 1, 1, false, 0.05f, 40f, FishGrade.Harpoon, "A great black finless whale with a white chin, a bowed jaw and ice scars across its crown; it sings on the aurora shelf by day and is two hundred years old.");
                case "Fish_Pit_GlimmerSquid": return T(0.03f, 0.35f, 2.6f, 4, 12, false, 0f, 1f, FishGrade.Blade, "A pale gold mayfly as long as a hand with tall clear wings veined green, blue and violet; at night a swarm of them rises over the aurora shelf like a little aurora.");
                case "Fish_Pit_SquatLobster": return T(0.05f, 0.4f, 1.4f, 4, 10, false, 0.05f, 2f, FishGrade.Blade, "A small white folded-up lobster with long claws that swarms over the whale fall's bones by day.");
                case "Fish_Pit_Rattail": return T(0.3f, 1.0f, 1.8f, 3, 7, false, 0.05f, 3f, FishGrade.Blade, "A big-headed grey fish whose body tapers to a thread; comes to the whale fall at night in slow lines.");
                case "Fish_Pit_VentOctopus": return T(0.1f, 0.6f, 2.0f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A small white, almost blind octopus that hunts shrimp among the sulphur springs' yellow crusts by day.");
                case "Fish_Pit_Eelpout": return T(0.2f, 0.8f, 1.0f, 2, 5, false, 0f, 2f, FishGrade.Blade, "A pink, frog-faced eel-like fish that lies in the sulphur springs at night between the hot and cold water.");
                case "Fish_Pit_Lanternfish": return T(0.02f, 0.2f, 2.4f, 6, 14, false, 0f, 1f, FishGrade.Blade, "A small silver fish with rows of little lights that hangs in thick clouds in the glowing curtain by day.");
                case "Fish_Pit_Loosejaw": return T(0.2f, 0.6f, 3.6f, 1, 3, true, 0.8f, 2f, FishGrade.Harpoon, "A black fish with a floorless jaw and a red light under its eye that hunts divers in the glowing curtain at night.");
                case "Fish_Pit_BrineCrab": return T(0.12f, 0.5f, 3.4f, 2, 6, false, 0f, 1f, FishGrade.Blade, "A small round shorebird, pale grey and white blushed pink, that runs the brine lake's shore by day along the line where the brine meets the sea, and never goes in.");
                case "Fish_Pit_BrineSkater": return T(0.4f, 1.2f, 4.2f, 1, 3, false, 0.1f, 3f, FishGrade.Blade, "A grey-green lizard salted white, with crests on its head, back and tail, that runs across the brine lake's heavy surface at night as if it were ice.");
                case "Fish_Pit_BasketShrimp": return T(0.02f, 0.1f, 1.2f, 2, 2, false, 0f, 1f, FishGrade.Blade, "A pair of little clear shrimp that live their whole lives together inside a glass sponge; always two.");
                case "Fish_Pit_Rockfish": return T(0.4f, 1.0f, 2.0f, 1, 3, false, 0.15f, 4f, FishGrade.Blade, "A spiny red-orange rockfish that hunts shrimp among the sponge cathedral's glass pillars at night.");
                case "Fish_Pit_Shipworm": return T(0.05f, 0.4f, 0.4f, 3, 8, false, 0f, 1f, FishGrade.Blade, "A long pale clam that bores through the ship graveyard's wrecks by day; why they are falling apart.");
                case "Fish_Pit_GhostNet": return T(0.4f, 1.2f, 0.6f, 1, 2, false, 0.4f, 1f, FishGrade.Blade, "A grey-green jelly like a lost fishing net that drifts through the ship graveyard at night, tangling what it touches.");
                case "Fish_Pit_FlamboyantCuttle": return T(0.05f, 0.3f, 1.0f, 1, 3, false, 0.05f, 1f, FishGrade.Blade, "A small cuttlefish that walks on its arms across the kraken's garden by day, flashing purple, yellow and white.");
                case "Fish_Pit_HumboldtSquid": return T(0.8f, 1.6f, 3.8f, 3, 6, true, 0.9f, 6f, FishGrade.Harpoon, "A person-long red squid that hunts the kraken's garden at night in packs and surrounds divers.");
                case "Fish_Pit_Pearlfish": return T(0.02f, 0.15f, 2.0f, 2, 6, false, 0f, 1f, FishGrade.Blade, "A thin clear eel-like fish that lives inside the pearl beds' giant clams by day.");
                case "Fish_Pit_Cowrie": return T(0.05f, 0.3f, 0.4f, 1, 4, false, 0f, 1f, FishGrade.Blade, "A sea snail with a glossy cream shell that comes out on the pearl beds at night; its shell was once money.");
                case "Fish_Pit_Mandarinfish": return T(0.02f, 0.15f, 1.4f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A little fish painted in blue and orange swirls that pecks over the prism caves' crystal by day.");
                case "Fish_Pit_CrystalJelly": return T(0.05f, 0.4f, 0.6f, 2, 6, false, 0.05f, 1f, FishGrade.Blade, "A jelly as clear as crystal with a ring of green light round its rim, glowing in the prism caves at night.");
                case "Fish_Pit_Cladoselache": return T(0.8f, 1.6f, 3.6f, 1, 3, false, 0.25f, 6f, FishGrade.Harpoon, "One of the first sharks, slim and grey with its mouth at the front; patrols the fossil bed by day.");
                case "Fish_Pit_Leedsichthys": return T(4.0f, 5.0f, 1.4f, 1, 1, false, 0.02f, 45f, FishGrade.Harpoon, "The biggest fish there has ever been, pale and gentle, that drifts over the fossil bed at night with its mouth open.");
                case "Fish_Pit_MeteorSnail": return T(0.08f, 0.45f, 0.3f, 1, 4, false, 0.0f, 2.0f, FishGrade.Blade, "A chiton with eight overlapping plates of black pitted iron grown from the fallen stars, that rasps the silver dust with iron teeth by day and clamps flat to the stone when struck.");
                case "Fish_Pit_Constellation": return T(1.4f, 2.6f, 1.2f, 1, 1, false, 0.05f, 6.0f, FishGrade.Harpoon, "A great black basket star whose branching arms are dotted with white lights in patterns, that spreads itself on the fallen stars' floor at night like a piece of sky, and lets go an arm to get away.");
                case "Fish_Pit_Remora": return T(0.1f, 0.5f, 3.2f, 3, 8, false, 0f, 1f, FishGrade.Blade, "A grey fish with a sucker on its head that waits on the leviathan's road by day for something big to hitch a ride on.");
                case "Fish_Pit_BlackSwallower": return T(0.05f, 0.3f, 2.4f, 1, 2, false, 0.4f, 1f, FishGrade.Blade, "A small black fish that can swallow a fish ten times its size whole, hunting the leviathan's road at night.");
                case "Fish_Pit_CraterCrab": return T(0.15f, 0.7f, 0.6f, 2, 5, false, 0f, 1f, FishGrade.Blade, "A fat sandy-pink worm tufted with red gills that lives in a U of a burrow under the hollow moon's dust, eating its way along; a little crater at one end and a coil of cast at the other.");
                case "Fish_Pit_Earthshine": return T(0.2f, 0.6f, 1.6f, 3, 7, false, 0f, 2f, FishGrade.Blade, "A round fish that glows blue and white like the earth seen from the moon, rising over the hollow moon at night.");
                case "Fish_Pit_TongueBiter": return T(0.02f, 0.15f, 1.0f, 2, 6, false, 0.2f, 1f, FishGrade.Blade, "A pale louse that eats a fish's tongue and takes its place; crawls between the black maw's teeth by day.");
                case "Fish_Pit_ToothHermit": return T(0.05f, 0.4f, 2.6f, 1, 3, false, 0.3f, 2f, FishGrade.Blade, "A slim little blue-black fish with a pale stripe and two long fangs in its lower jaw that lives in a hollowed-out fallen tooth on the black maw, poking its head out at night. Its bite is venomous.");
                case "Fish_Pit_CloudWhale": return T(2.6f, 4.2f, 1.2f, 1, 1, false, 0.02f, 30f, FishGrade.Harpoon, "A low, broad armoured dinosaur, white and soft-grey with knobs like the tops of clouds, that crops the drowned sky's cloud floor by day so slowly that divers mistake it for the floor, and swings a bony club on its tail.");
                case "Fish_Pit_Owlfish": return T(0.6f, 1.4f, 3.4f, 1, 2, true, 0.8f, 6f, FishGrade.Harpoon, "A big-eyed brown fish with silent fringed fins that hunts the drowned sky at night like an owl, divers too.");
                case "Fish_Pit_Corpuscle": return T(0.02f, 0.1f, 2.6f, 8, 16, false, 0f, 1f, FishGrade.Blade, "A flat round copper-red disc, the larva of a beetle, that clings flat to the beating heart's floor and goes tumbling round the layer by day in rivers of thousands.");
                case "Fish_Pit_WhiteCell": return T(0.8f, 1.6f, 2.6f, 1, 3, true, 0.9f, 4f, FishGrade.Harpoon, "A pale shapeless thing that drifts through the beating heart at night and engulfs anything that does not belong, divers too.");
                case "Fish_Pit_Batfish": return T(0.1f, 0.4f, 0.8f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A flat brown fish with bright red lips that walks on its fins between the drowned hall's statues by day.");
                case "Fish_Pit_Sexton": return T(0.5f, 1.2f, 1.4f, 1, 2, false, 0.1f, 5f, FishGrade.Harpoon, "A dog-sized, hairless, wrinkled, pale pink rodent, almost blind, with four great yellow front teeth outside its lips, that sweeps the drowned hall at night, carrying off the silt and the dead.");
                case "Fish_Pit_Archivist": return T(1.2f, 2.0f, 1.4f, 1, 1, false, 0.1f, 10f, FishGrade.Harpoon, "An old orange-red orangutan with great cheek pads and very long arms that walks the drowned library's aisles by day, slowly, picking up fallen books and carrying them about in its arms.");
                case "Fish_Pit_CandleJelly": return T(0.06f, 0.45f, 2.8f, 1, 4, false, 0.05f, 1f, FishGrade.Blade, "A small plain olive-brown bird with a yellow patch on the shoulder like a candle flame that eats wax: it goes along the drowned library's shelves at night eating the candle stubs, and follows divers about.");
                case "Fish_Pit_Jewelfish": return T(0.02f, 0.2f, 3.4f, 4, 10, false, 0f, 1f, FishGrade.Blade, "A finger-long treehopper under a great shining helmet of metallic green shot with gold that sips sap from the glass garden's flowers by day, and flashes in the light when it jumps.");
                case "Fish_Pit_GlassEel": return T(0.02f, 0.15f, 2.8f, 6, 14, false, 0f, 1f, FishGrade.Blade, "A young eel so clear only its eyes and spine show, slipping by the hundred through the glass garden at night.");
                case "Fish_Pit_Clapper": return T(0.15f, 0.5f, 2.8f, 2, 5, false, 0.05f, 2f, FishGrade.Blade, "A crow-sized black-and-chestnut bird with a bright yellow tail that hangs its long woven nest inside the bells of the field of bells, where the clapper would be, so that the bell rings each time it goes in or out.");
                case "Fish_Pit_PortholeOctopus": return T(0.2f, 0.7f, 3.0f, 1, 2, false, 0.1f, 3f, FishGrade.Blade, "A furry black-and-brass jumping spider the size of a cat that lives in old diving helmets in the field of bells and looks out of the portholes at night with its two huge round front eyes.");
                case "Fish_Pit_BloombackDugong": return T(2.5f, 3.2f, 1.2f, 1, 1, false, 0f, 10f, FishGrade.Harpoon, "A big gentle sea cow with a flower bed growing on its back, that comes to the drowned garden now and then.");
                case "Fish_Pit_GoldenManta": return T(2.2f, 3.4f, 3.0f, 1, 1, false, 0f, 6f, FishGrade.Harpoon, "A manta ray the colour of old gold, wider than a boat, that comes now and then to the blazing reef.");
                case "Fish_Pit_SnowballSunfish": return T(0.5f, 1.0f, 1.6f, 1, 1, false, 0.3f, 4f, FishGrade.Blade, "A Pallas's cat, a little wild cat so round, thick-furred and frosted over that it looks like a snowball with a small, cross face; now and then it pads along the ice grotto's ledges under the roof, and whatever it brushes against is frosted over.");
                case "Fish_Pit_CrownedCrab": return T(0.8f, 1.2f, 1.0f, 1, 1, false, 0.4f, 8f, FishGrade.Harpoon, "An old red crab whose shell has grown lumps of real gold, seen in the sunken city's square now and then.");
                case "Fish_Pit_GhostWhale": return T(6.0f, 7.0f, 2.0f, 1, 1, false, 0f, 20f, FishGrade.Harpoon, "A pale see-through whale that circles the whale fall now and then, as if looking for something it lost.");
                case "Fish_Pit_ImmortalJelly": return T(0.02f, 0.25f, 0.5f, 1, 1, false, 0f, 1f, FishGrade.Blade, "A tiny clear jelly with a red heart that turns young again when it grows old, drifting now and then through the jellyfish bloom.");
                case "Fish_Pit_PhoenixFish": return T(0.6f, 1.2f, 4.0f, 1, 1, false, 0.2f, 5f, FishGrade.Blade, "A long red-and-gold fish whose fins burn at the edges, seen now and then in the lava gardens' hottest cracks.");
                case "Fish_Pit_PhantomJelly": return T(3.0f, 5.0f, 1.0f, 1, 1, false, 0f, 4f, FishGrade.Harpoon, "A huge dark red jelly with four curtain-like arms, drifting up out of the pressing dark now and then.");
                case "Fish_Pit_StellerSeaCow": return T(4.0f, 5.2f, 1.0f, 1, 1, false, 0f, 12f, FishGrade.Harpoon, "A giant bark-skinned sea cow, hunted out of the world above, that comes now and then to graze the kelp cathedral.");
                case "Fish_Pit_GlassStag": return T(0.9f, 1.4f, 1.2f, 1, 1, false, 0.3f, 8f, FishGrade.Harpoon, "A tall pale crab with branching antlers of clear glass, seen walking through the glass forest now and then.");
                case "Fish_Pit_WhiteWaterBear": return T(0.9f, 1.3f, 0.6f, 1, 1, false, 0.1f, 4f, FishGrade.Harpoon, "A pale blue rotifer as big as a dog, a ringed body that telescopes in and out, with a double crown of beating hairs at its head like two wheels turning; it lies frozen in the brinicles for thousands of years at a time, and now and then it thaws and inches away over the salt like a leech.");
                case "Fish_Pit_BlueWhale": return T(8.0f, 9.0f, 2.4f, 1, 1, false, 0f, 20f, FishGrade.Harpoon, "The biggest thing that ever lived, blue-grey and mottled, sieving the twilight shelf for krill now and then.");
                case "Fish_Pit_Titanichthys": return T(3.5f, 4.6f, 1.8f, 1, 1, false, 0f, 8f, FishGrade.Harpoon, "A huge armoured prehistoric fish with no teeth, swimming now and then down the amber trench, jaw hanging open.");
                case "Fish_Pit_AuroraSiren": return T(1.6f, 2.4f, 2.8f, 1, 1, false, 0f, 6f, FishGrade.Harpoon, "A long pale seal-like creature with green lights like the aurora's, that comes now and then to sing on the aurora shelf.");
                case "Fish_Pit_KettleOctopus": return T(1.2f, 1.8f, 1.2f, 1, 1, false, 0.6f, 9f, FishGrade.Blade, "A great purple octopus that comes now and then to brood her eggs on the brine vents, for years.");
                case "Fish_Pit_AsphaltSturgeon": return T(2.4f, 3.4f, 1.4f, 1, 1, false, 0f, 6f, FishGrade.Harpoon, "A huge black centuries-old sturgeon coated in pitch, that comes up out of the tar pits now and then.");
                case "Fish_Pit_BrimstoneHellbender": return T(1.0f, 1.6f, 0.8f, 1, 1, false, 0.2f, 6f, FishGrade.Harpoon, "A person-long sulphur-yellow giant salamander that comes now and then to soak in the sulphur springs.");
                case "Fish_Pit_ChoirmasterAngler": return T(1.0f, 1.5f, 1.2f, 1, 1, false, 0.3f, 10f, FishGrade.Harpoon, "A big pale anglerfish with a lure like a bone baton, that conducts the bone choir now and then.");
                case "Fish_Pit_LookingGlassRay": return T(1.2f, 2.2f, 3.4f, 1, 1, false, 0.1f, 5f, FishGrade.Harpoon, "A silver arowana as long as a boat, every scale on it the size of a hand and polished like a mirror, that comes to the mirror floor now and then and lies along it; a diver looking at it sees themselves a hundred times over.");
                case "Fish_Pit_DriftingEye": return T(1.2f, 1.8f, 0.6f, 1, 1, false, 0f, 2f, FishGrade.Harpoon, "A barrel-sized white eye trailing threads, that drifts up into the unbottom now and then and watches the divers.");
                case "Fish_Pit_LanternWhaleShark": return T(5.0f, 6.0f, 2.2f, 1, 1, false, 0f, 10f, FishGrade.Harpoon, "A gentle enormous whale shark whose pale streaks shine blue like lanterns, coming now and then through the glowing curtain.");
                case "Fish_Pit_PickledPlesiosaur": return T(1.0f, 1.6f, 2.4f, 1, 1, false, 0.1f, 6f, FishGrade.Harpoon, "A great auk, the big black-and-white diving bird hunted out of the world above long ago, kept in the brine lake so long that it is pale, wrinkled and salted through like a pickle, and still swimming; now and then it comes up and looks around, blinking, as if it had just woken.");
                case "Fish_Pit_SpongeHermit": return T(1.0f, 1.6f, 0.8f, 1, 1, false, 0.3f, 9f, FishGrade.Harpoon, "A cart-wheel-sized hermit crab wearing a whole glass sponge for a shell, hiding among the sponge cathedral now and then.");
                case "Fish_Pit_BarnacleShark": return T(2.6f, 3.6f, 3.0f, 1, 1, true, 0.9f, 18f, FishGrade.Harpoon, "A huge old bull bison that has lived so long in the water that its hump is crusted with barnacles like a hull, with the broken shafts of old harpoons still in its back from the whalers who took it for something else. Now and then it wades back into the ship graveyard, looking the wrecks over one by one, and it charges divers there.");
                case "Fish_Pit_PaperArgonaut": return T(0.2f, 0.6f, 1.2f, 1, 1, false, 0f, 2f, FishGrade.Blade, "A small octopus in a round paper-thin shell she made herself, drifting through the kraken's garden now and then.");
                case "Fish_Pit_PearlDragon": return T(0.8f, 1.6f, 3.0f, 1, 1, false, 0.4f, 8f, FishGrade.Harpoon, "A slender sea dragon with mother-of-pearl scales that comes to the pearl beds now and then to steal their pearls.");
                case "Fish_Pit_PrismCuttle": return T(0.4f, 0.9f, 4.0f, 1, 1, false, 0f, 3f, FishGrade.Blade, "A kingfisher as big as a goose, whose feathers have no colour of their own but split the light like the prism caves do, so it flashes blue, green and copper as it turns; it comes to the caves now and then and dives, and divers who watch it too long see colours afterwards that have no names.");
                case "Fish_Pit_Hallucigenia": return T(0.4f, 0.9f, 0.6f, 1, 1, false, 0.1f, 3f, FishGrade.Blade, "A thin jointed creature on seven pairs of long legs with spines along its back, walking across the fossil bed now and then.");
                case "Fish_Pit_WishingStar": return T(0.4f, 0.9f, 1.4f, 1, 1, false, 0f, 2f, FishGrade.Blade, "A tanuki, a little round raccoon dog, warm all through and glowing faintly from inside like a coal, as if it had swallowed a fallen star; seen now and then padding over the fallen stars' silver dust and leaving a shining track. Divers who touch one make a wish without meaning to.");
                case "Fish_Pit_LeviathanCalf": return T(2.0f, 3.0f, 3.2f, 1, 1, false, 0.2f, 12f, FishGrade.Harpoon, "A boat-long young leviathan, gold-banded and curious, that comes down the leviathan's road now and then.");
                case "Fish_Pit_MoonHare": return T(0.8f, 1.2f, 0.4f, 1, 1, false, 0f, 2f, FishGrade.Blade, "A dog-sized pale grey sea slug with long ears like a hare's, hopping across the hollow moon now and then.");
                case "Fish_Pit_ToothFairy": return T(0.1f, 0.4f, 3.4f, 1, 1, false, 0f, 1f, FishGrade.Blade, "A little white fish with lace-wing fins that carries off the black maw's fallen teeth now and then.");
                case "Fish_Pit_ThunderRay": return T(2.0f, 3.4f, 4.0f, 1, 1, false, 0.4f, 10f, FishGrade.Harpoon, "A teratorn, the biggest bird that ever flew, black, with wings as wide as a boat and white sparks crackling along them, that very rarely flies slow and huge through the drowned sky's clouds; the rain pitohuis follow it like gulls follow a ship.");
                case "Fish_Pit_PacemakerJelly": return T(1.2f, 2.0f, 0.6f, 1, 1, false, 0f, 2f, FishGrade.Harpoon, "A barrel-sized red jelly that throbs with light like a heartbeat, very rarely in the beating heart.");
                case "Fish_Pit_StoneCarp": return T(1.4f, 1.8f, 0.8f, 1, 1, false, 0.1f, 6f, FishGrade.Harpoon, "A carved stone carp that left its plinth, swimming very rarely down the drowned hall.");
                case "Fish_Pit_Bookworm": return T(0.6f, 1.6f, 0.8f, 1, 1, false, 0f, 3f, FishGrade.Blade, "A person-long pale worm with words showing through its skin, eating very rarely through the drowned library.");
                case "Fish_Pit_Hummingfish": return T(0.02f, 0.2f, 5.0f, 1, 1, false, 0f, 1f, FishGrade.Blade, "A tiny emerald fish hovering on blurring fins in the glass garden, very rarely seen.");
                case "Fish_Pit_ClockworkSnail": return T(0.5f, 1.0f, 1.0f, 1, 1, false, 0f, 2f, FishGrade.Blade, "A ticking sea snail with a shell of brass, creeping very rarely across the field of bells.");
                case "Fish_Pit_EggThief": return T(0.08f, 0.4f, 3.0f, 3, 8, false, 0f, 2f, FishGrade.Blade, "A small yellow wrasse with a black collar that robs the egg orchard's eggs by day, in gangs.");
                case "Fish_Pit_NursemaidShrimp": return T(0.03f, 0.3f, 1.6f, 4, 9, false, 0f, 1f, FishGrade.Blade, "A pink shrimp that licks the egg orchard's eggs clean by day.");
                case "Fish_Pit_PrunerCrab": return T(0.05f, 0.35f, 2.8f, 2, 6, false, 0.05f, 1.5f, FishGrade.Blade, "A stocky brick-red finch whose bill tips cross like a pair of shears, that goes over the egg orchard's trees by day snipping the dead eggs off them, and is tame enough to sit on a diver's hand.");
                case "Fish_Pit_Hatchling": return T(0.02f, 0.25f, 2.6f, 6, 14, false, 0f, 1f, FishGrade.Blade, "Tiny pale see-through fish with big black eyes and yolks, hatching from the egg orchard by night in clouds.");
                case "Fish_Pit_BroodEel": return T(0.9f, 1.8f, 2.4f, 1, 2, false, 0.6f, 7f, FishGrade.Harpoon, "A feathered dinosaur as big as a man, cream barred with rust, with a tall blue crest and a toothless parrot's beak, that sits on the egg orchard's eggs by night with its feathered arms spread over them, and goes for anyone who takes one.");
                case "Fish_Pit_EggWarden": return T(1.0f, 2.0f, 3.6f, 1, 3, true, 0.9f, 9f, FishGrade.Harpoon, "A low, stocky, short-legged red-brown wild dog that patrols the egg orchard by night in a little pack, whistling to each other, and hunts whatever comes near the eggs.");
                case "Fish_Pit_EggMother": return T(3.0f, 4.5f, 0.6f, 1, 1, false, 0f, 6f, FishGrade.Harpoon, "A cichlid as big as a house, pale gold and faintly barred, her long fins spotted gold-brown like eggs, that very rarely comes drifting down the egg orchard's rows; she carries her young in her mouth, and wherever she passes, hatchlings come swimming out of it.");
                case "Fish_Pit_UpsideDownCatfish": return T(0.1f, 0.5f, 2.0f, 3, 8, false, 0f, 2f, FishGrade.Blade, "A small spotted catfish that swims belly-up, the right way up for the upside-down sea, by day.");
                case "Fish_Pit_BlueDragon": return T(0.02f, 0.3f, 0.8f, 2, 6, false, 0f, 2f, FishGrade.Blade, "A finger-long blue and silver sea slug that floats belly-up on the upside-down sea by day, and stings.");
                case "Fish_Pit_BlueButton": return T(0.03f, 0.3f, 0.4f, 3, 8, false, 0f, 1f, FishGrade.Blade, "A coin-sized blue disc with a tentacle fringe, drifting on the upside-down sea by day.");
                case "Fish_Pit_CassiopeaJelly": return T(0.2f, 0.7f, 0.4f, 2, 6, false, 0f, 2f, FishGrade.Blade, "A jelly that lies on its back with its frilled arms up, on the upside-down sea by night.");
                case "Fish_Pit_KeelShark": return T(1.2f, 2.2f, 3.2f, 1, 2, true, 0.85f, 10f, FishGrade.Harpoon, "A long twig-thin spider with two enormous staring eyes that hangs head-down from the upside-down sea at night holding a square of woolly silk, and throws it over divers who pass beneath.");
                case "Fish_Pit_MoonGazer": return T(0.3f, 0.8f, 1.6f, 1, 4, false, 0f, 3f, FishGrade.Blade, "A silver fish with great upturned eyes that hangs head-down all night on the upside-down sea, gazing below.");
                case "Fish_Pit_EveningRay": return T(1.6f, 2.6f, 0.8f, 1, 1, false, 0.05f, 4f, FishGrade.Harpoon, "A giant gourami as big as a cow, the colour of a sunset, rose and gold above and violet beneath, that comes very rarely to the upside-down sea to breathe at its floor and blow bubble nests there; while it is there the sea goes golden and the falling bubbles come down thick as rain.");
                case "Fish_Pit_LashMite": return T(0.1f, 0.5f, 0.8f, 3, 8, false, 0f, 2f, FishGrade.Blade, "A pale long-legged mite, hand-sized, that lives among the open eye's lashes by day.");
                case "Fish_Pit_Tearfish": return T(0.05f, 0.4f, 1.4f, 3, 7, false, 0f, 1f, FishGrade.Blade, "A clear tear-shaped fish that wells up out of the open eye's floor by day.");
                case "Fish_Pit_Floater": return T(0.05f, 0.6f, 0.6f, 2, 6, false, 0f, 1f, FishGrade.Blade, "A pale see-through knotted thread that drifts across the open eye by day, always to one side.");
                case "Fish_Pit_CataractJelly": return T(0.2f, 0.8f, 0.2f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A milky slime mould, one great single cell, that creeps out over the open eye's floor at night as a fan of branching pale veins and clouds it white where it lies; where it spreads far, the eye goes blind in patches until morning, when it draws back.");
                case "Fish_Pit_LidCrab": return T(0.9f, 1.4f, 3.2f, 1, 3, true, 0.9f, 12f, FishGrade.Harpoon, "A pink crab blotched red like a sore eye that lies among the open eye's lashes at night and hunts divers.");
                case "Fish_Pit_Sandmonger": return T(0.08f, 0.4f, 1.8f, 2, 5, false, 0f, 1f, FishGrade.Blade, "A small grey pouched fish that leaves grit at the roots of the open eye's lashes at night.");
                case "Fish_Pit_PotHermit": return T(0.3f, 0.8f, 1.6f, 1, 3, false, 0.2f, 4f, FishGrade.Blade, "A flat, dark, glossy whip scorpion with thick pincer-arms and a long thin whip of a tail that lives in the drowned kitchen's copper pans, and sprays vinegar when it is bothered.");
                case "Fish_Pit_Sugarfish": return T(0.08f, 0.4f, 2.2f, 4, 9, false, 0f, 1f, FishGrade.Blade, "A plump pink white-speckled fish that eats the old sugar off the drowned kitchen's shelves by day.");
                case "Fish_Pit_LadleEel": return T(0.2f, 0.6f, 2.0f, 2, 5, false, 0.05f, 2f, FishGrade.Blade, "A duck with a glossy green head, chestnut flanks and a huge long flat bill like a ladle that swims round and round in the drowned kitchen's pots by day, stirring them, and comes to divers for scraps.");
                case "Fish_Pit_Scullion": return T(0.05f, 0.35f, 3.0f, 4, 10, false, 0f, 1f, FishGrade.Blade, "A thin grey whiskered fish that cleans the drowned kitchen's floor of scraps at night, in dozens.");
                case "Fish_Pit_CleaverPrawn": return T(0.6f, 1.2f, 3.4f, 1, 2, true, 0.9f, 13f, FishGrade.Harpoon, "An arm-long steel-grey prawn with cleaver-sharp forelegs that hunts divers in the drowned kitchen at night.");
                case "Fish_Pit_SteamJelly": return T(0.05f, 0.4f, 2.4f, 3, 8, false, 0f, 1f, FishGrade.Blade, "A great pale green moth with an eyespot on each wing and long curling tails that rises off the drowned kitchen's stoves at night in clouds, like steam, drawn to the warmth.");
                case "Fish_Pit_StockpotTurtle": return T(1.4f, 2.2f, 1.0f, 1, 1, false, 0.3f, 6f, FishGrade.Harpoon, "An old grey donkey with a great black iron stockpot strapped to its back, bubbling, with something rich in it that has been simmering for a hundred years; very rarely it plods through the drowned kitchen, and every stove it passes flares up.");
                case "Fish_Pit_Saltfin": return T(0.08f, 0.4f, 2.2f, 4, 9, false, 0f, 1f, FishGrade.Blade, "A small white fish crusted in salt crystals that licks the salt cathedral's pillars by day.");
                case "Fish_Pit_HaliteCrab": return T(0.4f, 1.0f, 0.8f, 1, 3, false, 0.1f, 4.0f, FishGrade.Blade, "A horseshoe crab, pink under a domed shell that grows a crust of rock salt knob on knob until it moults the lot, that plods among the salt cathedral's pillars by day and keeps away from divers.");
                case "Fish_Pit_SaltSunfish": return T(1.6f, 2.6f, 0.4f, 1, 2, false, 0.1f, 4.0f, FishGrade.Harpoon, "A great grey sea hare, a sea slug the size of a cow with two ears on its head, flecked with salt, that licks the salt cathedral's pillars smooth by day; frightened, it clouds the water purple and goes.");
                case "Fish_Pit_PillarEel": return T(0.4f, 1.2f, 0.6f, 1, 3, false, 0.0f, 2.0f, FishGrade.Blade, "A salt-white seahorse as long as an arm that curls its tail round the salt cathedral's pillars at night, so still it looks carved; the father carries the young, and if he dies, they swim free.");
                case "Fish_Pit_BrineShark": return T(1.2f, 2.2f, 3.0f, 1, 1, true, 0.9f, 15.0f, FishGrade.Harpoon, "A sawfish the grey-pink of rock salt, its skin rough as a salt block and its long saw toothed with salt, that hunts divers in the salt cathedral at night; strike it and its skin grazes you raw.");
                case "Fish_Pit_CenserJelly": return T(0.05f, 0.5f, 0.5f, 3, 8, false, 0.0f, 1.0f, FishGrade.Blade, "A little coal-red glowing tube of many tiny animals that hangs on a thread of its own at night in the salt cathedral, swinging, trailing sweet smoke; touched, it flashes and dazzles.");
                case "Fish_Pit_RoseRay": return T(2.2f, 3.4f, 0.2f, 1, 1, false, 0.0f, 4.0f, FishGrade.Harpoon, "A sand dollar as wide as the cathedral's great window, its flat round shell patterned like the window's rose in panes of red and gold, that very rarely creeps down the nave colouring the floor; struck, it sinks flat and lets its shell take the blow.");
                case "Fish_Pit_Coinfish": return T(0.06f, 0.35f, 2.4f, 4, 10, false, 0f, 1f, FishGrade.Blade, "A slim fish as golden as a new coin that flickers in shoals over the wishing floor by day.");
                case "Fish_Pit_BucketCrab": return T(0.1f, 0.4f, 2.6f, 2, 6, false, 0f, 1f, FishGrade.Blade, "A plump sandy, finely barred ground bird with an orange face that walks the wishing floor by day and soaks its belly feathers in the buckets, to carry water to the others.");
                case "Fish_Pit_RopeEel": return T(0.5f, 1.4f, 1.2f, 1, 3, false, 0.1f, 3f, FishGrade.Blade, "A brown horsehair worm as long as a rope and as thick as a thumb, knotted and twisted on itself, that hangs down out of the dark over the wishing floor by day like an old well rope, and wraps round whatever takes hold of it.");
                case "Fish_Pit_WishJelly": return T(0.08f, 0.4f, 2.8f, 3, 8, false, 0f, 1.5f, FishGrade.Blade, "A small round black-and-white seabird with a huge striped bill that carries coins up off the wishing floor at night, a row of them crosswise in its bill, and the whole flock bursts up together when one is hurt.");
                case "Fish_Pit_PennyShark": return T(1.4f, 2.4f, 2.8f, 1, 2, true, 0.9f, 13f, FishGrade.Harpoon, "A long verdigris-green crocodile with a very thin snout ending in a knob, whose stomach is full of swallowed coins and rings that rattle as it comes; it hunts divers on the wishing floor at night.");
                case "Fish_Pit_Grubber": return T(0.08f, 0.35f, 3.6f, 1, 3, false, 0.05f, 1f, FishGrade.Blade, "A small brown sengi with a long twitching trunk of a nose and white-ringed eyes that turns the wishing floor's coins over at night, looking for what lives under them, and keeps some; it is gone in a flash if a diver comes near.");
                case "Fish_Pit_PennyTurtle": return T(1.2f, 2.0f, 2.6f, 1, 1, false, 0.5f, 8f, FishGrade.Harpoon, "A huge old warthog whose mud-caked hide is stuck all over with coins, thousands of them, every one stuck there by a wish that came true; very rarely it trots across the wishing floor, and where it walks, coins fall off it.");
                case "Fish_Pit_Gawper": return T(0.1f, 0.45f, 1.8f, 4, 9, false, 0f, 1f, FishGrade.Blade, "A silver fish with staring eyes that crowds the upturned aquarium's glass by day, staring.");
                case "Fish_Pit_GlassLicker": return T(0.15f, 0.5f, 1.2f, 2, 5, false, 0f, 1f, FishGrade.Blade, "A speckled brown sucker-mouthed fish that cleans the upturned aquarium's glass by day.");
                case "Fish_Pit_Docent": return T(0.4f, 1.0f, 1.6f, 1, 3, false, 0.1f, 4f, FishGrade.Blade, "A solemn slate-blue fish that leads shoals from tank to tank in the upturned aquarium by day.");
                case "Fish_Pit_TankJelly": return T(0.08f, 0.4f, 2.4f, 2, 6, false, 0f, 1.5f, FishGrade.Blade, "A pale owl with a white heart-shaped face that perches on the upturned aquarium's tanks at night and presses its face to the glass, watching the lamps in the dry rooms; it is gone without a sound when a diver comes.");
                case "Fish_Pit_Turnkey": return T(1.2f, 2.2f, 2.4f, 1, 2, true, 0.9f, 13f, FishGrade.Harpoon, "A long, low, iron-grey hunter from before the dinosaurs with a tall rust-coloured sail on its back, ribbed like the bars of a cell door, that hunts divers in the upturned aquarium at night. It carries a key in its jaws.");
                case "Fish_Pit_Snorer": return T(0.8f, 1.6f, 0.8f, 1, 2, false, 0.1f, 6f, FishGrade.Harpoon, "A fat speckled grouper that sleeps all night on the upturned aquarium's floor, snoring.");
                case "Fish_Pit_CuratorRay": return T(1.2f, 2.0f, 0.8f, 1, 1, false, 0.2f, 6f, FishGrade.Harpoon, "A great white ibis with a black head and a long curved black bill, that very rarely wades the length of the upturned aquarium, stopping at every tank to look in with one eye and then the other; when it reaches a diver, it stops, and looks for a long time.");
                case "Fish_Pit_Tagfish": return T(0.04f, 0.35f, 1.8f, 5, 12, false, 0.0f, 1.0f, FishGrade.Blade, "A little paper-brown sand hopper spotted with dark rings like punched holes that swarms over the lost property office's tags by day nibbling the string off them; startle one and the whole swarm springs away.");
                case "Fish_Pit_SockEel": return T(0.1f, 0.5f, 0.3f, 1, 3, false, 0.0f, 1.0f, FishGrade.Blade, "A sea slug banded in bright sock stripes, with a crest of soft fingers down its back, that lives in the lost property office's heaps of odd socks by day; brush against one and it stings with stings it stole from what it ate.");
                case "Fish_Pit_ClerkCrab": return T(0.2f, 0.6f, 1.0f, 1, 1, false, 0.1f, 4.0f, FishGrade.Blade, "A neat grey pistol shrimp with one great snapping claw that walks the lost property office's counter by day tapping things with its small claw, and punches claim tickets with a snap of the great one; grab it and the snap stuns.");
                case "Fish_Pit_MothJelly": return T(0.04f, 0.4f, 1.0f, 4, 9, false, 0.0f, 1.0f, FishGrade.Blade, "A dusty grey sea butterfly, a tiny swimming snail with two wings for a foot, that flutters up the lost property office's shelves at night eating the lost woollens, and flutters away from divers.");
                case "Fish_Pit_NightPorter": return T(1.0f, 1.8f, 3.0f, 1, 1, true, 1.0f, 14.0f, FishGrade.Harpoon, "A big dark triggerfish marked with pale lines like the braid on a uniform, that keeps the lost property office after closing, files away whatever it finds, and attacks any diver in its rounds; what it bites, it hangs on to.");
                case "Fish_Pit_WatchSnail": return T(0.1f, 0.45f, 1.2f, 1, 3, false, 0.0f, 1.0f, FishGrade.Blade, "A scallop with a round brass-coloured shell like the case of a pocket watch that swims the lost property office's shelves at night by clapping it; it ticks, and struck, it snaps shut.");
                case "Fish_Pit_UnclaimedWhale": return T(3.0f, 4.5f, 0.4f, 1, 1, false, 0.2f, 10.0f, FishGrade.Harpoon, "A vast grey walrus with a pale patch on its back like an old luggage label, very rarely, lying unclaimed on the lost property office's bottom shelf, waiting.");
                case "Fish_Pit_Soapfish": return T(0.1f, 0.45f, 1.6f, 3, 8, false, 0f, 1f, FishGrade.Blade, "A spotted brown fish whose skin lathers like soap, in the drowned bathhouse by day.");
                case "Fish_Pit_LoofahCrab": return T(0.2f, 0.6f, 0.5f, 1, 3, false, 0.0f, 1.0f, FishGrade.Blade, "A pale puffy cushion star, nubbled all over like a loofah, that scrubs the drowned bathhouse's tiles by day in slow circles and comes over to scrub any diver who stands still.");
                case "Fish_Pit_TowelRay": return T(0.6f, 1.4f, 0.8f, 1, 2, false, 0.0f, 2.0f, FishGrade.Harpoon, "A broad soft white flatworm, thick and nubbled like a bath towel with ruffled edges, that lies folded over the drowned bathhouse's pool rims by day and drapes itself round divers coming out of the water; cut it in two and both halves swim off.");
                case "Fish_Pit_SteamEel": return T(0.3f, 0.9f, 1.0f, 1, 3, false, 0.0f, 3.0f, FishGrade.Blade, "A long grey lungfish with thread-thin fins that comes out of the drowned bathhouse's pipes at night when the pools go cold and lies coiled in the empty basins breathing air, giving off a faint steam; it slips back into the pipes from divers.");
                case "Fish_Pit_ScaldShark": return T(0.9f, 1.8f, 4.2f, 1, 1, true, 0.9f, 12.0f, FishGrade.Harpoon, "A long boiled-pink barracuda with a jaw full of fangs that hunts divers in the drowned bathhouse at night after the pools go cold, furious about it; its bite scalds.");
                case "Fish_Pit_PlugSnail": return T(0.1f, 0.4f, 0.1f, 1, 3, false, 0.0f, 1.0f, FishGrade.Blade, "A black rubbery sea squirt exactly the size of a bath plug, its stolon trailing off it like the plug's chain, that sits in the drowned bathhouse's plugholes at night; pull it out and the pool drains, and struck, it clenches shut.");
                case "Fish_Pit_BathMatron": return T(2.2f, 3.4f, 0.6f, 1, 1, false, 0.2f, 10.0f, FishGrade.Harpoon, "A vast old grey hippopotamus, whiskered and pink about the ears, that very rarely keeps order in the drowned bathhouse.");
                case "Fish_Pit_Usherfish": return T(0.1f, 0.45f, 1.8f, 3, 8, false, 0f, 1f, FishGrade.Blade, "A crimson fish with brass button spots that shows divers to their seats in the drowned theatre by day.");
                case "Fish_Pit_CurtainJelly": return T(0.2f, 0.7f, 2.0f, 2, 5, false, 0f, 1.5f, FishGrade.Blade, "A scarlet pheasant with a golden crest and an orange-gold cape barred black, whose very long tails hang down like a curtain from the rail before the drowned theatre's stage by day; at noon they all come down at once, for the interval.");
                case "Fish_Pit_PromptCrab": return T(0.05f, 0.35f, 2.4f, 1, 3, false, 0.1f, 1f, FishGrade.Blade, "A slim grey songbird with white wing patches that lives in the drowned theatre's prompt box and knows every line of every play, having heard them all, and sings them back to whoever is on the stage, a little too loudly.");
                case "Fish_Pit_GhostLightJelly": return T(0.1f, 0.5f, 2.6f, 1, 2, false, 0.05f, 2f, FishGrade.Blade, "A tiny cream-coloured fox with enormous ears that sits alone in the middle of the drowned theatre's empty stage all night, its eyes throwing back the light like a lamp, as a theatre's ghost light does, so the ghosts can see to perform.");
                case "Fish_Pit_Understudy": return T(0.8f, 1.6f, 3.4f, 1, 2, true, 0.9f, 12f, FishGrade.Harpoon, "A slender tawny cat with black rosettes and huge dark eyes that mimics the calls of other animals to bring them near, and hunts divers on the drowned theatre's stage by night; when it is not hunting it performs, alone, every part it has ever learned.");
                case "Fish_Pit_FootlightSnail": return T(0.05f, 0.35f, 1.6f, 2, 6, false, 0f, 1f, FishGrade.Blade, "A long soft dark beetle with a rosy head-shield whose last belly segments are a lantern glowing warm amber from beneath, that lines the edge of the drowned theatre's stage at night and lights it from below.");
                case "Fish_Pit_Diva": return T(0.6f, 1.1f, 1.2f, 1, 1, false, 0.1f, 4f, FishGrade.Blade, "An indri, the biggest of the lemurs, black and white with a round teddy-bear face and great green eyes, who very rarely comes to the drowned theatre, climbs onto the stage, holds out her long arms and sings: a long wailing song that rises and falls, the kind indris sing in duets.");
                case "Fish_Pit_Cogfish": return T(0.1f, 0.45f, 0.4f, 3, 8, false, 0f, 1f, FishGrade.Blade, "A cog-toothed brass limpet that grazes the drowned clockworks' wheels in circles by day.");
                case "Fish_Pit_TickCrab": return T(0.1f, 0.4f, 1.0f, 2, 5, false, 0f, 1f, FishGrade.Blade, "A seed-sized sea firefly in a brass shell that snaps shut once a second, in the drowned clockworks.");
                case "Fish_Pit_PendulumRay": return T(0.8f, 1.6f, 0.4f, 1, 2, false, 0f, 2f, FishGrade.Harpoon, "A great bronze sea lily that hangs from the drowned clockworks' pendulum and swings with it.");
                case "Fish_Pit_CuckooEel": return T(0.3f, 0.9f, 0.9f, 1, 3, false, 0.2f, 3f, FishGrade.Blade, "A squat red-barred toadfish that pops out of the drowned clockworks' little doors on the hour and hoots.");
                case "Fish_Pit_RatchetShark": return T(1.1f, 1.9f, 2.8f, 1, 2, true, 0.9f, 14f, FishGrade.Harpoon, "A diver-long mantis shrimp, steel-blue, that hunts divers in the drowned clockworks at night.");
                case "Fish_Pit_HourglassSnail": return T(0.1f, 0.4f, 0.3f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A pale peanut worm pinched like an hourglass and full of sand, in the drowned clockworks at night.");
                case "Fish_Pit_Grandfather": return T(2.2f, 3.4f, 0.4f, 1, 1, false, 0.2f, 8f, FishGrade.Harpoon, "A vast wood-shelled turtle marked like a clock face, very rarely in the drowned clockworks.");
                case "Fish_Pit_Lensfish": return T(0.1f, 0.45f, 1.2f, 3, 8, false, 0f, 1f, FishGrade.Blade, "A glass-clear copepod with two great lens eyes, that looks through the drowned observatory's lenses by day.");
                case "Fish_Pit_OrreryCrab": return T(0.2f, 0.6f, 0.8f, 1, 3, false, 0f, 2f, FishGrade.Blade, "A dark blue brittle star with a coloured planet on the tip of each arm, in the drowned observatory by day.");
                case "Fish_Pit_ChartRay": return T(0.8f, 1.6f, 0.6f, 1, 2, false, 0.2f, 6f, FishGrade.Harpoon, "A flat night-blue carpet shark spotted like a star chart, lying still in the drowned observatory by day.");
                case "Fish_Pit_CometEel": return T(0.3f, 0.9f, 2.4f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A white, blue-banded flying fish that skims across the drowned observatory at night, once, and is gone.");
                case "Fish_Pit_EclipseShark": return T(1.1f, 1.9f, 3.3f, 1, 2, true, 0.9f, 14f, FishGrade.Harpoon, "A black sea lion that blots out the floor's lights and hunts divers in the drowned observatory at night.");
                case "Fish_Pit_MoonSnail": return T(0.1f, 0.4f, 0.3f, 1, 3, false, 0f, 1f, FishGrade.Blade, "An abalone with a pale glowing moon of a shell that waxes and wanes, in the drowned observatory at night.");
                case "Fish_Pit_Astronomer": return T(2.2f, 3.4f, 0.6f, 1, 1, false, 0.2f, 8f, FishGrade.Harpoon, "A vast old grey narwhal, mottled like a night sky, that very rarely looks through the drowned observatory's telescopes.");
                case "Fish_Pit_CradleFry": return T(0.05f, 0.2f, 1.2f, 4, 10, false, 0f, 0.5f, FishGrade.Blade, "A tiny glass-clear lancelet that hangs over the drowned nursery's cradles in clouds by day.");
                case "Fish_Pit_RattleCrab": return T(0.2f, 0.5f, 0.8f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A pink boxfish full of swallowed pebbles that rattles across the drowned nursery by day.");
                case "Fish_Pit_MobileJelly": return T(0.1f, 0.4f, 0.3f, 2, 6, false, 0f, 1f, FishGrade.Blade, "A scrap of driftwood hung with goose barnacles that turns slowly over the drowned nursery's cradles by day.");
                case "Fish_Pit_LullabyEel": return T(0.2f, 0.7f, 0.8f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A long lilac pipefish that hums a lullaby between the drowned nursery's cradles at night.");
                case "Fish_Pit_BogeyShark": return T(1.0f, 1.8f, 2.4f, 1, 2, true, 0.9f, 12f, FishGrade.Harpoon, "A great dark frogfish that hides under the drowned nursery's cradles by day and hunts divers at night.");
                case "Fish_Pit_NightlightSnail": return T(0.1f, 0.4f, 0.2f, 1, 3, false, 0f, 1f, FishGrade.Blade, "An oyster with a softly glowing orange shell, on the drowned nursery's cradle rails at night.");
                case "Fish_Pit_Nursemaid": return T(2.0f, 3.2f, 0.5f, 1, 1, false, 0.1f, 6f, FishGrade.Harpoon, "A vast old grey manatee who very rarely comes to the drowned nursery and rocks every cradle.");
                case "Fish_Pit_Stampfish": return T(0.1f, 0.4f, 1.4f, 2, 6, false, 0f, 1f, FishGrade.Blade, "A red and cream mudskipper that clings flat to letters in the sea's post office by day.");
                case "Fish_Pit_FrankingCrab": return T(0.2f, 0.6f, 1.0f, 1, 3, false, 0.1f, 3f, FishGrade.Blade, "An ink-blue paddlefish that brings its paddle down on every letter in the sea's post office by day.");
                case "Fish_Pit_EnvelopeRay": return T(0.8f, 1.6f, 0.3f, 1, 2, false, 0.1f, 6f, FishGrade.Harpoon, "A great cream mussel that lies shut on the sea's post office floor by day like an unopened envelope.");
                case "Fish_Pit_SealingWaxEel": return T(0.3f, 0.9f, 1.0f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A wax-red fireworm that presses itself over open letters in the sea's post office at night.");
                case "Fish_Pit_DeadLetterShark": return T(1.0f, 1.8f, 2.4f, 1, 2, true, 0.9f, 12f, FishGrade.Harpoon, "A grey-blue electric ray that guards the undelivered letters and hunts divers in the sea's post office at night.");
                case "Fish_Pit_InkwellSnail": return T(0.1f, 0.4f, 0.3f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A fanworm in a glossy black tube with a quill of a crown, that writes on the post office's desks at night.");
                case "Fish_Pit_Postmaster": return T(2.0f, 3.2f, 0.5f, 1, 1, false, 0.1f, 8f, FishGrade.Harpoon, "A vast old grey pelican, its pouch full of post, who very rarely comes to the sea's post office and sorts it.");
                case "Fish_Pit_CandyflossJelly": return T(0.05f, 0.3f, 0.5f, 3, 8, false, 0f, 1f, FishGrade.Blade, "A fluffy pink puff of soft coral that drifts over the drowned fairground by day in clouds.");
                case "Fish_Pit_HooplaCrab": return T(0.2f, 0.6f, 1.0f, 1, 3, false, 0f, 2f, FishGrade.Blade, "A small penguin with a crest of bright tufts like prizes, that stands about the drowned fairground by day.");
                case "Fish_Pit_DodgemRay": return T(0.8f, 1.5f, 1.2f, 1, 2, false, 0.1f, 6f, FishGrade.Harpoon, "A big cherry-red porcupinefish that bumps into everything in the drowned fairground by day.");
                case "Fish_Pit_GhostTrainEel": return T(0.3f, 0.9f, 1.6f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A long white blind olm that comes out of the dark into a diver's face at the drowned fairground at night.");
                case "Fish_Pit_BarkerShark": return T(1.0f, 1.8f, 3.2f, 1, 2, true, 0.9f, 12f, FishGrade.Harpoon, "A great red-throated cormorant that hunts divers round the drowned fairground's stalls at night.");
                case "Fish_Pit_MirrorCarp": return T(0.3f, 0.8f, 1.0f, 2, 5, false, 0f, 1f, FishGrade.Blade, "A little armoured sea moth polished like a looking glass, hanging by the dozen in the drowned fairground.");
                case "Fish_Pit_CalliopeWhale": return T(2.4f, 3.6f, 0.6f, 1, 1, false, 0.1f, 8f, FishGrade.Harpoon, "A vast old marine iguana, cream and gilt like a carousel dragon, whose snort plays the drowned fairground's organ.");
                case "Fish_Pit_KeeperWrasse": return T(0.05f, 0.3f, 1.6f, 2, 6, false, 0f, 1f, FishGrade.Blade, "A small bright blue fish that cleans the cages of the drowned menagerie by day.");
                case "Fish_Pit_PeanutCrab": return T(0.1f, 0.4f, 1.0f, 2, 6, false, 0.1f, 2f, FishGrade.Blade, "A knobbly tan crab like a monkey nut, in the drowned menagerie's sawdust by day.");
                case "Fish_Pit_SawdustFlounder": return T(0.4f, 1.0f, 0.8f, 1, 3, false, 0.1f, 3f, FishGrade.Blade, "A speckled flatfish the colour of sawdust, on the drowned menagerie's floor by day.");
                case "Fish_Pit_Escapologist": return T(0.1f, 0.5f, 2.2f, 1, 2, false, 0f, 1f, FishGrade.Blade, "A small sandy mouse with a back of stiff pale spines that gets out of every cage in the drowned menagerie at night, through the bars or under the door or by the lock, and into the next; caught, its skin tears away and it runs off without it.");
                case "Fish_Pit_TigerShark": return T(1.0f, 1.8f, 3.2f, 1, 2, true, 0.9f, 12f, FishGrade.Harpoon, "A lean rust-red wild dog with a white throat and a heavy black-tipped tail that was the menagerie's man-eater, kept at the back and fed at seven; at night in the drowned menagerie it is out of its cage, whistling to its pair in the dark, and it hunts divers.");
                case "Fish_Pit_BarsEel": return T(0.2f, 0.7f, 1.2f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A black-and-silver banded eel that lies along the cage bars in the drowned menagerie at night.");
                case "Fish_Pit_SeaElephant": return T(2.4f, 3.6f, 0.5f, 1, 1, false, 0.1f, 8f, FishGrade.Harpoon, "A vast old grey seal who very rarely comes back to the drowned menagerie.");
                case "Fish_Pit_PorterCrab": return T(0.2f, 0.6f, 1.0f, 1, 3, false, 0.1f, 3f, FishGrade.Blade, "A big-mouthed maroon jawfish that carries lost things up and down the drowned railway station's platforms by day.");
                case "Fish_Pit_SignalRay": return T(0.8f, 1.5f, 0.8f, 1, 2, false, 0.1f, 5f, FishGrade.Harpoon, "A dark grey flying gurnard spotted red like a signal at danger, lying across the drowned railway station's tracks by day.");
                case "Fish_Pit_WhistleFish": return T(0.05f, 0.3f, 1.8f, 3, 8, false, 0f, 1f, FishGrade.Blade, "A brass-yellow razorfish that swims head down in shoals and whistles, round the drowned railway station's clock by day.");
                case "Fish_Pit_CoalEel": return T(0.3f, 0.9f, 0.6f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A squat coal-black water bear with ember spots, from the drowned railway station's bunkers at night.");
                case "Fish_Pit_GuardShark": return T(1.0f, 1.8f, 3.2f, 1, 2, true, 0.9f, 12f, FishGrade.Harpoon, "A navy-blue swordfish that walks the drowned railway station's platforms at night and hunts divers without a ticket.");
                case "Fish_Pit_TailLampSnail": return T(0.1f, 0.4f, 0.3f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A railroad glowworm with a red lamp at its tail, creeping along the drowned railway station's rails at night.");
                case "Fish_Pit_NightMail": return T(2.4f, 3.6f, 0.6f, 1, 1, false, 0.1f, 8f, FishGrade.Harpoon, "A vast chain of comb jellies, dark navy and lit like the windows of a train, very rarely in the drowned railway station.");
                case "Fish_Pit_LensJelly": return T(0.1f, 0.4f, 0.6f, 2, 6, false, 0f, 1f, FishGrade.Blade, "A glassy jelly with a lamp at its middle, in the drowned lighthouse by day.");
                case "Fish_Pit_FoghornCod": return T(0.5f, 1.2f, 1.0f, 1, 4, false, 0.1f, 3f, FishGrade.Blade, "A fat grey cod that lows like a foghorn, in the drowned lighthouse by day.");
                case "Fish_Pit_StairEel": return T(0.05f, 0.3f, 2.0f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A small soft-grey bird with a black throat, a long fine bill and crimson wings spotted white, that goes down the drowned lighthouse's spiral stair by day a step at a time, round and round, always down, flicking its red wings open at every step.");
                case "Fish_Pit_WreckerAngler": return T(0.8f, 1.6f, 2.6f, 1, 2, true, 0.9f, 11f, FishGrade.Harpoon, "A black anglerfish with a false yellow light, that lures and hunts divers in the drowned lighthouse at night.");
                case "Fish_Pit_Wickfish": return T(0.3f, 0.8f, 2.6f, 2, 4, false, 0.1f, 2f, FishGrade.Blade, "A dark brown hawk with a pale streaked head and a forked tail that carries a stick from a fire in its talons, its tip still alight, and goes round the drowned lighthouse at night in twos and threes, as if lighting the lamps. In fog, a stair with one by it is lit and can be found; butchered, it leaves a wick-light.");
                case "Fish_Pit_BeamRay": return T(0.8f, 1.5f, 0.8f, 1, 2, false, 0.1f, 6f, FishGrade.Harpoon, "A dark ray whose small white lights go round like a lighthouse beam, in the drowned lighthouse at night.");
                case "Fish_Pit_Lightkeeper": return T(2.2f, 3.4f, 0.6f, 1, 1, false, 0.1f, 8f, FishGrade.Harpoon, "An enormous old oilskin-yellow grouper, dark-spotted, very rarely in the drowned lighthouse at dusk.");
                case "Fish_Pit_BathingCapJelly": return T(0.1f, 0.4f, 0.4f, 2, 6, false, 0f, 1f, FishGrade.Blade, "A round pink sea pansy petalled with white polyps like a flowery bathing cap, bobbing over the drowned lido's pools by day.");
                case "Fish_Pit_CostumeMullet": return T(0.1f, 0.4f, 1.6f, 3, 8, false, 0.2f, 1f, FishGrade.Blade, "A little damselfish striped navy and white like an old bathing costume, that does lengths of the drowned lido in shoals by day.");
                case "Fish_Pit_DeckchairCrab": return T(0.3f, 0.8f, 0.7f, 1, 3, false, 0f, 2f, FishGrade.Blade, "A flat cream plaice spotted red like deckchair canvas, lounging on the drowned lido's terraces by day.");
                case "Fish_Pit_TurnstileEel": return T(0.3f, 0.9f, 1.0f, 1, 3, false, 0.2f, 2f, FishGrade.Blade, "A steel-grey caecilian ringed with brass, that coils in the drowned lido's turnstiles at night and lets nobody in without a ticket.");
                case "Fish_Pit_ChlorineRay": return T(0.05f, 0.3f, 1.2f, 2, 5, false, 0f, 1f, FishGrade.Blade, "A little cleaner goby with a glowing green stripe, smelling of swimming baths, in the drowned lido at night.");
                case "Fish_Pit_DrainShark": return T(1.0f, 1.8f, 2.8f, 1, 2, true, 0.9f, 12f, FishGrade.Harpoon, "A great mottled snakehead from the deep-end drain, that breathes air and hunts divers in the drowned lido at night.");
                case "Fish_Pit_Lifeguard": return T(1.6f, 2.6f, 1.0f, 1, 1, false, 0.1f, 6f, FishGrade.Harpoon, "A great red-brown capybara that very rarely sits in the drowned lido's lifeguard chair, calm, watching, whistling.");
                case "Fish_Pit_MannequinCrab": return T(0.3f, 0.8f, 0.8f, 1, 3, false, 0.1f, 3f, FishGrade.Blade, "A plaster-white egret that stands posed in the drowned department store's windows by day, as still as a mannequin.");
                case "Fish_Pit_HatboxSnail": return T(0.1f, 0.4f, 0.2f, 2, 5, false, 0f, 1f, FishGrade.Blade, "A round cream-and-pink banded lamp shell like a hatbox, stacked on the drowned department store's counters by day.");
                case "Fish_Pit_PriceTagSquid": return T(0.1f, 0.4f, 1.4f, 2, 6, false, 0f, 1f, FishGrade.Blade, "A white butterflyfish with a black spot like the hole in a price tag and a thread trailing from its fin, between the drowned department store's rails by day.");
                case "Fish_Pit_LiftAngler": return T(0.3f, 0.9f, 0.9f, 1, 2, false, 0.2f, 4f, FishGrade.Blade, "A maroon diving bell spider that rides the drowned department store's lift shaft at night in a bell of air as big as a lift car.");
                case "Fish_Pit_FurCuttle": return T(0.6f, 1.2f, 0.3f, 1, 3, false, 0.1f, 4f, FishGrade.Blade, "A shaggy brown sloth that hangs among the drowned department store's coats at night, and looks exactly like one.");
                case "Fish_Pit_FloorwalkerShark": return T(1.1f, 2.0f, 2.4f, 1, 2, true, 0.9f, 13f, FishGrade.Harpoon, "A charcoal-grey crocodile with pale cuffs that patrols the drowned department store's aisles at night, and hunts.");
                case "Fish_Pit_GrottoSeal": return T(1.8f, 3.0f, 1.0f, 1, 1, false, 0.1f, 8f, FishGrade.Harpoon, "A vast old reindeer, red-harnessed and white-ruffed, its antlers hung with tinsel, that very rarely sits in the drowned department store's grotto.");
                case "Fish_Pit_UsherCrab": return T(0.15f, 0.5f, 0.8f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A gold-armoured pineconefish with a little torch of light on its jaw, that shows divers to their seats in the drowned planetarium by day.");
                case "Fish_Pit_DomeJelly": return T(0.1f, 0.4f, 0.3f, 2, 6, false, 0f, 1f, FishGrade.Blade, "A little tadpole of a larvacean in a vast clear house of its own making, drifting under the drowned planetarium's dome by day.");
                case "Fish_Pit_OrreryFish": return T(0.05f, 0.3f, 1.4f, 3, 8, false, 0f, 1f, FishGrade.Blade, "A glossy blue-black whirligig beetle spotted gold like planets, going round and round the drowned planetarium's projectors in circles by day.");
                case "Fish_Pit_ProjectorOctopus": return T(0.4f, 1.0f, 0.6f, 1, 2, false, 0.2f, 4f, FishGrade.Harpoon, "A broad-headed stargazer, eyes on top looking up, speckled with points of light, that sits on the drowned planetarium's projector lenses at night.");
                case "Fish_Pit_MeteorEel": return T(0.1f, 0.4f, 2.6f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A glass-clear arrow worm with a white streak, that shoots across the drowned planetarium's dome at night like a falling star.");
                case "Fish_Pit_BlackoutShark": return T(1.0f, 1.8f, 2.6f, 1, 2, true, 0.9f, 12f, FishGrade.Harpoon, "A black jaguar like a hole in the sky, its rosettes seen only in starlight, that swims and hunts in the drowned planetarium at night.");
                case "Fish_Pit_CraterWhale": return T(2.4f, 3.6f, 0.6f, 1, 1, false, 0.1f, 8f, FishGrade.Harpoon, "A vast pale pufferfish blown up as round as a full moon and pocked with craters, that very rarely hangs under the drowned planetarium's dome.");
                case "Fish_Pit_WaltzCrab": return T(0.2f, 0.6f, 1.0f, 2, 5, false, 0.1f, 2f, FishGrade.Blade, "A crimson-crested grebe that dances in pairs across the drowned ballroom by day.");
                case "Fish_Pit_ChandelierJelly": return T(0.05f, 0.3f, 0.2f, 2, 6, false, 0f, 1f, FishGrade.Blade, "A glowing gnat larva that hangs threads of beaded silk like crystal drops among the drowned ballroom's chandeliers by day.");
                case "Fish_Pit_SequinFish": return T(0.05f, 0.3f, 1.8f, 4, 10, false, 0f, 1f, FishGrade.Blade, "A silver sardine spotted dark like sequins, turning about the drowned ballroom in glittering shoals by day.");
                case "Fish_Pit_TangoSquid": return T(0.3f, 0.8f, 0.9f, 1, 2, false, 0.2f, 4f, FishGrade.Harpoon, "A red-and-white lionfish, all frills and spines like a flamenco dress, that dances the tango in the drowned ballroom at night.");
                case "Fish_Pit_MaskCuttle": return T(0.2f, 0.6f, 0.9f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A gold-and-blue angelfish banded across the eyes like a mask, drifting about the drowned ballroom at night, never the same twice.");
                case "Fish_Pit_CutInShark": return T(1.0f, 1.8f, 2.8f, 1, 2, true, 0.9f, 12f, FishGrade.Harpoon, "A great black frigatebird with a forked tail like a tailcoat and a white shirtfront, that cuts in on dancers in the drowned ballroom at night, and hunts.");
                case "Fish_Pit_WallflowerWhale": return T(2.0f, 3.2f, 0.8f, 1, 1, false, 0.1f, 8f, FishGrade.Harpoon, "A vast shy lilac-grey tapir that very rarely sits by the drowned ballroom's wall all night, and nobody asks it to dance.");
                case "Fish_Pit_OddSockCrab": return T(0.2f, 0.6f, 0.7f, 2, 4, false, 0.0f, 1.0f, FishGrade.Blade, "A pink, yellow-spotted sea cucumber shaped like a lost sock, with a cuff of blue tentacles, that creeps in and out of the drowned launderette's machines by day, keeps away from divers, and leaves a piece of itself behind when frightened.");
                case "Fish_Pit_SudsJelly": return T(0.1f, 0.5f, 0.8f, 3, 7, false, 0.0f, 1.0f, FishGrade.Blade, "A ring of clear little barrel salps, banded soap-blue and frothing like suds, that drifts about the drowned launderette by day; hurt one and the whole chain scatters, and a dead chain lets its buds go.");
                case "Fish_Pit_LintFish": return T(0.15f, 0.5f, 1.0f, 2, 5, false, 0.0f, 1.0f, FishGrade.Blade, "A sea mouse: a fat grey bristle worm all over felt like dryer fluff, fringed with shimmering bristles, that shuffles about the drowned launderette by day and follows divers about; handled roughly, it prickles.");
                case "Fish_Pit_SpinSquid": return T(0.6f, 1.3f, 5.0f, 2, 4, false, 0.3f, 6.0f, FishGrade.Harpoon, "A small pale grey dolphin with a blue stripe from eye to tail that spins round and round in the drowned launderette's machines at night, in twos and threes, and nurses its hurt.");
                case "Fish_Pit_IroningRay": return T(0.4f, 1.0f, 1.0f, 1, 2, false, 0.2f, 4.0f, FishGrade.Harpoon, "A slipper lobster flat and pointed as an iron, warm as a hot one, that walks over the drowned launderette's folding tables at night pressing whatever it walks over; its pinch is hot, and struck, it shuts its plates.");
                case "Fish_Pit_TumbleShark": return T(0.7f, 1.6f, 3.0f, 1, 1, true, 0.9f, 10.0f, FishGrade.Harpoon, "A sea snake white as a sheet, faintly banded grey, with a flat paddle tail, that hunts divers in the drowned launderette at night: it wraps what it catches and rolls over and over with it, and its bite numbs.");
                case "Fish_Pit_DryerSeal": return T(2.0f, 3.0f, 1.6f, 1, 1, false, 0.4f, 14.0f, FishGrade.Harpoon, "A big bear with thick cream fur fluffy as a towel out of the dryer that very rarely sleeps in the drowned launderette's biggest dryer; woken, what it catches it hugs and does not let go.");
                case "Fish_Pit_ChalkCrab": return T(0.1f, 0.4f, 0.2f, 2, 5, false, 0f, 1f, FishGrade.Blade, "A giant foraminiferan, a one-celled thing in a coiled chalk shell, that creeps along the drowned school's chalk ledges by day trailing white threads.");
                case "Fish_Pit_PencilFish": return T(0.2f, 0.4f, 1.5f, 3, 9, false, 0f, 1f, FishGrade.Blade, "A lead-dark, yellow-bellied pencil of a fish that swims in straight lines across the drowned school by day.");
                case "Fish_Pit_HopscotchSnail": return T(0.2f, 0.5f, 0.8f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A pale frog marked with faint squares like a rubbed-out hopscotch grid, that hops round the drowned school's playground by day, one square at a time.");
                case "Fish_Pit_TruantSquid": return T(0.2f, 0.6f, 1.2f, 1, 3, false, 0.2f, 2f, FishGrade.Blade, "An orange-and-white clownfish, the class clown, that sits at the back of the drowned school's empty classrooms at night.");
                case "Fish_Pit_PrefectCuttle": return T(0.2f, 0.6f, 0.5f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A caddisfly larva in a case of navy and gold pebbles like a school blazer, patrolling the drowned school's corridors at night.");
                case "Fish_Pit_HeadmasterShark": return T(1.0f, 1.8f, 2.4f, 1, 2, true, 0.9f, 12f, FishGrade.Harpoon, "A great black-gowned marabou stork with a long bill to look down, that hunts the drowned school's corridors at night.");
                case "Fish_Pit_LollipopWhale": return T(2.6f, 3.8f, 0.8f, 1, 1, false, 0.1f, 9f, FishGrade.Harpoon, "A vast white elephant in a yellow-spotted coat that very rarely waits at the drowned school's gate, trunk up like a lollipop sign.");
                case "Fish_Pit_PottingCrab": return T(0.25f, 0.5f, 0.6f, 1, 3, false, 0.1f, 3f, FishGrade.Blade, "A pocket gopher with fur the colour of a terracotta pot, that digs in the drowned greenhouse's pots by day and carries things off in its cheeks.");
                case "Fish_Pit_GreenflyJelly": return T(0.05f, 0.3f, 0.9f, 6, 14, false, 0f, 1f, FishGrade.Blade, "A water flea, see-through and green as a new leaf, that rows about in clouds along the drowned greenhouse's glass by day and settles on every green thing.");
                case "Fish_Pit_LadybirdSnail": return T(0.1f, 0.4f, 0.7f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A ladybird as big as a saucer, glossy red with seven black spots, that climbs the drowned greenhouse's canes by day eating the greenfly. Lucky.");
                case "Fish_Pit_HawkmothSquid": return T(0.2f, 0.6f, 2.2f, 1, 4, false, 0.1f, 2f, FishGrade.Blade, "A long-snouted nectar bat, dusty moth-brown, that comes into the drowned greenhouse at night and hangs at the glass, looking up at the colony's lamps.");
                case "Fish_Pit_NightshadeCuttle": return T(0.4f, 0.7f, 0.3f, 1, 2, false, 0.2f, 4f, FishGrade.Blade, "A slow loris purple-black as a nightshade berry, huge-eyed, that creeps among the drowned greenhouse's beds at night, hand over hand. Its bite is poison.");
                case "Fish_Pit_ThornShark": return T(0.9f, 1.6f, 2.8f, 1, 2, true, 0.9f, 11f, FishGrade.Harpoon, "A great grey shrike, the butcher bird, black-masked, that hunts the drowned greenhouse's aisles at night and hangs what it catches on the rose thorns.");
                case "Fish_Pit_OrchidWhale": return T(2.2f, 3.4f, 0.5f, 1, 1, false, 0.1f, 7f, FishGrade.Harpoon, "A vast pink fairy armadillo, its thin shell orchid-pink and see-through, that very rarely lies along the drowned greenhouse's roof.");
                case "Fish_Pit_PopcornCrab": return T(0.15f, 0.4f, 1.1f, 2, 5, false, 0.1f, 2f, FishGrade.Blade, "An earwig pale butter-yellow blotched white like popcorn, that creeps under the drowned cinema's seats by day after the dropped popcorn, and is mistaken for it.");
                case "Fish_Pit_IcesJelly": return T(0.05f, 0.3f, 0.3f, 4, 10, false, 0f, 1f, FishGrade.Blade, "An ice-cream-cone worm in a cornet of pastel sand, that goes up and down the drowned cinema's aisles by day, and comes round at the interval.");
                case "Fish_Pit_ReelSnail": return T(0.2f, 0.5f, 0.4f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A dark millipede ringed in silver that winds itself up flat like a reel of film, and goes round the drowned cinema's projection room by day.");
                case "Fish_Pit_NewsreelSquid": return T(0.3f, 0.6f, 1.8f, 1, 3, false, 0.1f, 3f, FishGrade.Blade, "A grey parrot, every grey of an old film, that perches before the drowned cinema's screen at night and reads the news, in a newsreel voice.");
                case "Fish_Pit_UsheretteCuttle": return T(0.25f, 0.6f, 1.2f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A lanternfly in an usherette's red and gold, its long snout lit at the tip like a torch, that shows nobody to their seats in the drowned cinema at night.");
                case "Fish_Pit_LateShowShark": return T(1.0f, 1.9f, 2.8f, 1, 2, true, 0.9f, 12f, FishGrade.Harpoon, "A great silver tarpon scaled like sequins, that comes down the drowned cinema's aisles in the late show and takes anyone out of their seat.");
                case "Fish_Pit_SilverScreenWhale": return T(2.4f, 3.4f, 0.6f, 1, 1, false, 0.1f, 9f, FishGrade.Harpoon, "A vast silverback gorilla, its broad back silver-white as a screen, that very rarely sits before the drowned cinema's screen, and the films play on its back.");
                case "Fish_Pit_TinSoldierCrab": return T(0.15f, 0.4f, 1.0f, 3, 7, false, 0.1f, 2f, FishGrade.Blade, "A soldier ant enamelled like a tin soldier, red coat and blue trousers, that marches in columns along the drowned toyshop's shelves by day.");
                case "Fish_Pit_MarbleJelly": return T(0.05f, 0.3f, 0.4f, 4, 10, false, 0f, 1f, FishGrade.Blade, "A volvox, a hollow ball of a thousand tiny cells, clear pale blue with yellow young inside and a red twist like a marble's, rolling about the drowned toyshop by day.");
                case "Fish_Pit_SpinningTopSnail": return T(0.2f, 0.5f, 1.4f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A red-necked phalarope, a little grey wading bird striped gold, that spins round and round on the spot in the drowned toyshop by day like a top.");
                case "Fish_Pit_JackInTheBoxSquid": return T(0.3f, 0.6f, 1.6f, 1, 3, false, 0.1f, 3f, FishGrade.Blade, "A meerkat that waits folded down in a crack in the drowned toyshop's floor at night and springs up out of it, bolt upright, shrieking. Every hunter hears it.");
                case "Fish_Pit_PuppetCuttle": return T(0.3f, 0.6f, 0.5f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A chameleon rosy pink striped blue like a puppet's painted coat, that walks the drowned toyshop at night in little jerks, as if on strings.");
                case "Fish_Pit_NutcrackerShark": return T(1.1f, 1.8f, 2.5f, 1, 2, true, 0.9f, 13f, FishGrade.Harpoon, "A spotted hyena with a jaw that cracks anything, that patrols the drowned toyshop at night and cracks whatever it catches.");
                case "Fish_Pit_TeddySeal": return T(2.4f, 3.4f, 0.4f, 1, 1, false, 0.1f, 7f, FishGrade.Harpoon, "A vast soft koala the warm brown of an old teddy bear, with great round fluffy ears, that very rarely sits on the drowned toyshop's bottom shelf.");
                case "Fish_Pit_CrustyCrab": return T(0.1f, 0.4f, 1.4f, 3, 7, false, 0f, 1f, FishGrade.Blade, "A house sparrow, crust-brown and flecked with flour, that hops along the drowned bakery's counters by day after the crumbs.");
                case "Fish_Pit_DoughJelly": return T(0.9f, 1.6f, 0.8f, 1, 3, false, 0.1f, 4f, FishGrade.Harpoon, "A camel the pale colour of risen dough, its one soft hump proving like a loaf, that kneels about the drowned bakery by day and gets up under divers in danger.");
                case "Fish_Pit_BunSnail": return T(0.15f, 0.4f, 0.3f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A hedgehog curled up tight as a sticky bun, glazed and brown, that trundles along the drowned bakery's shelves by day.");
                case "Fish_Pit_YeastSquid": return T(0.3f, 0.6f, 1.0f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A piglet beige-pink as proving dough, its snout always going, that snuffles about the drowned bakery at night and breathes on the loaves to make them rise.");
                case "Fish_Pit_FlourCuttle": return T(0.25f, 0.5f, 1.8f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A white rabbit dusted all over with flour, that thumps about the drowned bakery at night in a cloud of it, and leaves divers white all over.");
                case "Fish_Pit_RollingPinShark": return T(1.6f, 2.4f, 2.2f, 1, 2, true, 0.9f, 14f, FishGrade.Harpoon, "A rhinoceros the pale gold of an old wooden rolling pin, that comes down the drowned bakery's aisles at night and flattens whatever it finds.");
                case "Fish_Pit_WeddingCakeWhale": return T(2.4f, 3.4f, 0.6f, 1, 1, false, 0.1f, 7f, FishGrade.Harpoon, "A vast white swan, its feathers laid in tiers smooth as icing with pink sugar roses among them, that very rarely sits along the drowned bakery's counter, waiting to be cut.");
                case "Fish_Pit_TripodCrab": return T(0.8f, 1.6f, 1.4f, 1, 3, false, 0.1f, 4f, FishGrade.Harpoon, "A giraffe gone grey with age, patched like a lens cap, that stands stock still with its legs braced out like a camera tripod in the drowned studio by day.");
                case "Fish_Pit_FlashbulbJelly": return T(0.05f, 0.3f, 0.6f, 4, 10, false, 0f, 1f, FishGrade.Blade, "An ostracod, a seed shrimp in a round clear shell with a white heart, that drifts about the drowned studio by day and, now and then, goes off like a flashbulb.");
                case "Fish_Pit_SepiaSnail": return T(0.05f, 0.3f, 1.0f, 1, 4, false, 0f, 1f, FishGrade.Blade, "A moth in every shade of brown, faded at the edges like an old photograph, that settles on the drowned studio's frames by day and on clothes.");
                case "Fish_Pit_NegativeSquid": return T(0.6f, 1.2f, 2.0f, 1, 3, false, 0.2f, 5f, FishGrade.Harpoon, "A zebra in negative, black where it should be white and white where it should be dark, that stands among the drowned studio's drying prints at night.");
                case "Fish_Pit_DarkroomCuttle": return T(0.15f, 0.4f, 0.4f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A star-nosed mole, black velvet with great pink hands, the star on the end of its nose glowing safelight red over the drowned studio's trays at night.");
                case "Fish_Pit_ShutterShark": return T(0.9f, 1.5f, 2.6f, 1, 2, true, 0.9f, 11f, FishGrade.Harpoon, "A great eagle owl, black-brown as a camera body, with huge orange eyes like lenses that shut with a click, that hunts the drowned studio at night in the flash.");
                case "Fish_Pit_SepiaWhale": return T(2.2f, 3.2f, 1.0f, 1, 1, false, 0.1f, 8f, FishGrade.Harpoon, "A vast thylacine all in browns and creams like an old print, very rarely in the drowned studio, which is not so much a thylacine as a photograph of one.");
                case "Fish_Pit_BellhopCrab": return T(0.3f, 0.6f, 1.4f, 1, 4, false, 0.1f, 3f, FishGrade.Blade, "A raccoon with a red patch on its crown like a bellhop's pillbox cap, that scurries about the drowned hotel's lobby by day carrying things nobody asked it to carry.");
                case "Fish_Pit_RoomServiceJelly": return T(0.3f, 0.6f, 0.5f, 1, 3, false, 0f, 2f, FishGrade.Blade, "A pangolin of overlapping silver scales that curls up like the dome on a room-service tray, and trundles the drowned hotel's corridors by day.");
                case "Fish_Pit_DoormanSnail": return T(0.4f, 0.8f, 1.0f, 1, 2, false, 0.1f, 3f, FishGrade.Blade, "A peacock in green and blue braided gold like a doorman's greatcoat, its train held down behind like the coat's tails, that stands by the drowned hotel's revolving doors by day.");
                case "Fish_Pit_SleepwalkerSquid": return T(0.3f, 0.7f, 1.6f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A white sifaka with faraway orange eyes that goes sideways along the drowned hotel's corridors at night, arms held out in front of it like a sleepwalker's.");
                case "Fish_Pit_ChambermaidCuttle": return T(0.15f, 0.4f, 1.8f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A magpie neat as a chambermaid, black dress and white apron, that turns down the drowned hotel's beds at night and leaves a gold-foil chocolate on every pillow.");
                case "Fish_Pit_DoNotDisturbShark": return T(1.2f, 1.9f, 2.6f, 1, 2, true, 0.9f, 13f, FishGrade.Harpoon, "A cassowary, shaggy black with a bright blue neck and two red wattles hung like a sign on a door handle, that hunts the drowned hotel's corridors at night.");
                case "Fish_Pit_HoneymoonWhale": return T(2.4f, 3.4f, 0.5f, 1, 1, false, 0.1f, 6f, FishGrade.Harpoon, "A vast satin-pink axolotl with feathery gill frills like a corsage and a contented smile, very rarely drifting through the drowned hotel's lobby.");
                case "Fish_Pit_RollerCrab": return T(0.2f, 0.5f, 2.0f, 2, 5, false, 0.1f, 2f, FishGrade.Blade, "A little cherry-red stoat with a white front like a skating dress, that goes about the drowned rink by day so low and smooth it looks as if it is on wheels.");
                case "Fish_Pit_DiscoBallJelly": return T(0.1f, 0.4f, 1.6f, 3, 8, false, 0f, 1f, FishGrade.Blade, "A flying fish tiled all over in little silver mirrors, with four long veined fins like a dragonfly's wings and great blue eyes, that hovers high over the drowned rink by day, turning, throwing spots of light across the floor.");
                case "Fish_Pit_OrganistSnail": return T(0.3f, 0.7f, 0.9f, 1, 3, false, 0f, 2f, FishGrade.Blade, "A brown lyrebird with a great tail of silver-white plumes spread like a row of organ pipes, that sits at the drowned rink's organ by day and plays any song it has ever heard.");
                case "Fish_Pit_CouplesSkateSquid": return T(0.15f, 0.5f, 1.8f, 2, 4, false, 0.1f, 2f, FishGrade.Blade, "A lilac-grey sugar glider with huge dark eyes that comes out at night in the drowned rink, always two by two, gliding round the floor hand in hand.");
                case "Fish_Pit_SkateKeyCuttle": return T(0.1f, 0.4f, 1.0f, 1, 3, false, 0.1f, 1f, FishGrade.Blade, "A steel-grey cricket banded in silver, the colour of an old skate key, that chirps click, click at night in the drowned rink and tightens what is loose.");
                case "Fish_Pit_SpeedSkateShark": return T(1.0f, 1.7f, 2.8f, 1, 2, true, 0.9f, 12f, FishGrade.Harpoon, "A long lean black wolf with yellow eyes and yellow-tipped ears like the trim on a racing skater's suit, that hunts the drowned rink at night, in circles.");
                case "Fish_Pit_MirrorballWhale": return T(2.4f, 3.6f, 0.7f, 1, 1, false, 0.1f, 7f, FishGrade.Harpoon, "A vast silver arapaima, every one of its great scales a little round mirror, very rarely turning over the drowned rink.");
                case "Fish_Pit_SundaeCrab": return T(0.2f, 0.5f, 1.0f, 2, 5, false, 0.1f, 2f, FishGrade.Blade, "A round little guinea pig in strawberry, cream and chocolate patches with a cherry-red tuft on its crown, under the drowned parlour's chairs by day.");
                case "Fish_Pit_WaferJelly": return T(0.05f, 0.3f, 0.4f, 4, 10, false, 0f, 1f, FishGrade.Blade, "A wafer-gold sea pen, a feather of crisp ribbed leaves on a stalk, that drifts over the drowned parlour's counter by day and stands itself up in the tubs.");
                case "Fish_Pit_SprinkleSnail": return T(0.15f, 0.4f, 1.4f, 2, 4, false, 0f, 1f, FishGrade.Blade, "A glossy starling speckled all over in every colour like hundreds and thousands, that hops along the drowned parlour's counter by day and leaves sprinkles behind it, and on divers.");
                case "Fish_Pit_BrainFreezeSquid": return T(0.3f, 0.7f, 1.6f, 1, 3, false, 0.1f, 3f, FishGrade.Blade, "A white arctic fox with pale ice-blue eyes, so cold behind the eyes that anyone near it gets brain freeze, that comes out in the drowned parlour at night.");
                case "Fish_Pit_ScoopCuttle": return T(0.4f, 0.8f, 0.9f, 1, 3, false, 0.1f, 3f, FishGrade.Blade, "A sleek chocolate-brown beaver with a broad flat silver tail like the bowl of an ice-cream scoop, that goes along the drowned parlour's tubs at night smoothing them over.");
                case "Fish_Pit_KnickerbockerShark": return T(1.0f, 1.6f, 2.4f, 1, 2, true, 0.9f, 12f, FishGrade.Harpoon, "A heavy honey badger layered like a knickerbocker glory, chocolate below, cream and strawberry stripes above, that hunts the drowned parlour at night with a sweet tooth.");
                case "Fish_Pit_NeapolitanWhale": return T(2.4f, 3.4f, 0.4f, 1, 1, false, 0.1f, 6f, FishGrade.Harpoon, "A vast soft caterpillar banded strawberry, vanilla and chocolate like a block of neapolitan, very rarely creeping over the drowned parlour's counter as slowly as something melting.");
                case "Fish_Pit_LatherCrab": return T(0.15f, 0.4f, 1.2f, 2, 5, false, 0.1f, 1f, FishGrade.Blade, "A little froghopper that hides under a heap of its own white froth, like a shaving brush, under the drowned barber's chairs by day.");
                case "Fish_Pit_PoleJelly": return T(0.3f, 0.6f, 0.9f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A red panda with a long tail ringed red and white like a barber's pole, that climbs up and down in front of the drowned barber's mirrors by day.");
                case "Fish_Pit_WaxSnail": return T(0.1f, 0.4f, 1.4f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A plump bumblebee banded black and amber like a tin of moustache wax, among the drowned barber's jars by day, its legs loaded with wax.");
                case "Fish_Pit_StropSquid": return T(0.3f, 0.8f, 1.4f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A brown colugo with a skin as smooth as an old leather razor strop, that hangs itself flat from the drowned barber's chairs at night.");
                case "Fish_Pit_QuiffCuttle": return T(0.2f, 0.5f, 1.4f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A cinnamon hoopoe with a great black-tipped crest swept up like a quiff, that admires itself in the drowned barber's mirrors at night.");
                case "Fish_Pit_CutThroatShark": return T(1.0f, 1.8f, 2.6f, 1, 2, true, 0.9f, 12f, FishGrade.Harpoon, "A trout as long as a man, steel-grey and black-spotted, with a red slash under its jaw like a razor nick, that hunts the drowned barber's shop at night out of the mirrors.");
                case "Fish_Pit_HotTowelWhale": return T(2.4f, 3.4f, 0.5f, 1, 1, false, 0.1f, 7f, FishGrade.Harpoon, "A vast white yak with a coat like fluffy towelling, steaming all over, very rarely lying down over the drowned barber's chairs.");
                case "Fish_Pit_PillCrab": return T(0.15f, 0.4f, 1.0f, 2, 5, false, 0.1f, 2f, FishGrade.Blade, "A plump golden hamster, its cheek pouches stuffed with little coloured pills, under the drowned chemist's counters by day.");
                case "Fish_Pit_CarboyJelly": return T(0.05f, 0.3f, 1.0f, 4, 10, false, 0f, 1f, FishGrade.Blade, "A lacewing with clear green glassy wings and golden eyes, that hangs in the drowned chemist's window by day and throws green light like a carboy.");
                case "Fish_Pit_CoughDropSnail": return T(0.1f, 0.4f, 0.6f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A sleepy amber-gold dormouse that smells of honey and menthol, curled on the drowned chemist's drawers by day.");
                case "Fish_Pit_LeechSquid": return T(0.3f, 0.7f, 1.8f, 1, 3, false, 0.1f, 3f, FishGrade.Blade, "A dark olive mongoose, quick and low, that no poison touches, among the drowned chemist's jars at night, drawing out what is bad in a diver's blood.");
                case "Fish_Pit_PestleCuttle": return T(0.3f, 0.6f, 1.0f, 1, 3, false, 0.1f, 3f, FishGrade.Blade, "A round brown kiwi like a mortar, with a long bill like a pestle, that grinds at the drowned chemist's mortars at night.");
                case "Fish_Pit_PoisonShark": return T(1.2f, 1.9f, 2.2f, 1, 2, true, 0.9f, 12f, FishGrade.Harpoon, "A great bottle-green, purple-mottled monitor lizard with a forked tongue, that hunts the drowned chemist's shop at night by the coloured light.");
                case "Fish_Pit_ApothecaryWhale": return T(2.4f, 3.4f, 0.5f, 1, 1, false, 0.1f, 6f, FishGrade.Harpoon, "A vast grey anteater with a long nose and a great brush of a tail, very rarely going along the drowned chemist's drawers looking for the right one.");
                case "Fish_Pit_PinCrab": return T(0.15f, 0.4f, 1.2f, 2, 5, false, 0.1f, 2f, FishGrade.Blade, "A little striped tenrec bristling with quills like pins in a pincushion, under the drowned tailor's tables by day.");
                case "Fish_Pit_TapeJelly": return T(0.1f, 0.4f, 1.4f, 2, 6, false, 0f, 1f, FishGrade.Blade, "A small mustard-yellow bird-of-paradise trailing two long fine tail-ribbons marked off along their length like a tailor's tape, about the drowned tailor's shop by day.");
                case "Fish_Pit_ThimbleSnail": return T(0.15f, 0.4f, 0.9f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A soft silver-grey chinchilla with thimbles tucked away in its thick fur, along the drowned tailor's table edges by day.");
                case "Fish_Pit_ShearsSquid": return T(0.1f, 0.4f, 1.6f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A little olive tailorbird with a rust-red cap and a long sharp bill like a pair of shears, that sews in the drowned tailor's shop at night.");
                case "Fish_Pit_ChalkCuttle": return T(0.3f, 0.7f, 0.9f, 1, 3, false, 0.1f, 3f, FishGrade.Blade, "A pale chalk-grey platypus with a flat wedge of a bill like a piece of tailor's chalk, that draws lines across the drowned tailor's floor at night.");
                case "Fish_Pit_NeedleShark": return T(0.9f, 1.5f, 2.8f, 1, 2, true, 0.9f, 11f, FishGrade.Harpoon, "A hornet as big as a dog, silver and thread-red, with a sting as fine and long as a needle, that hunts the drowned tailor's shop at night along the seams.");
                case "Fish_Pit_BoltWhale": return T(2.4f, 3.4f, 0.6f, 1, 1, false, 0.1f, 6f, FishGrade.Harpoon, "A vast merino ram with a fleece like a bolt of brown tweed, very rarely between the drowned tailor's shelves, unrolling as it goes.");
                case "Fish_Pit_CornetCrab": return T(0.4f, 0.8f, 1.2f, 2, 5, false, 0.2f, 3f, FishGrade.Blade, "A park goose with a brass-yellow bill and a honk like a cornet, that goes about the drowned park's folding chairs in a gaggle by day.");
                case "Fish_Pit_SheetMusicJelly": return T(0.05f, 0.3f, 1.0f, 4, 10, false, 0f, 1f, FishGrade.Blade, "A paper-white butterfly with wings ruled in fine dark lines and spotted like notes on a stave, that settles on the drowned bandstand's music stands by day.");
                case "Fish_Pit_BenchSnail": return T(0.4f, 0.7f, 0.6f, 1, 3, false, 0.1f, 3f, FishGrade.Blade, "A broad slow wombat, bench-green and slatted, with a little brass plaque on its square rump, that ambles along the drowned park's flower beds by day.");
                case "Fish_Pit_BatonSquid": return T(0.2f, 0.6f, 1.2f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A black praying mantis with two long white forelegs held up in front like a conductor's batons, that beats time at night in the drowned park.");
                case "Fish_Pit_CymbalCuttle": return T(0.1f, 0.4f, 1.0f, 1, 3, false, 0.1f, 1f, FishGrade.Blade, "A gold cicada with two shining round plates on its sides like cymbals, that crashes them in the drowned park at night.");
                case "Fish_Pit_TubaShark": return T(1.2f, 1.9f, 2.4f, 1, 2, true, 0.9f, 12f, FishGrade.Harpoon, "A brass-gold lion with a great dark mane whorled like tubing, that hunts the drowned park at night to a slow oom-pah grunt it makes itself.");
                case "Fish_Pit_EuphoniumWhale": return T(2.4f, 3.6f, 0.6f, 1, 1, false, 0.1f, 7f, FishGrade.Harpoon, "A vast silver duck-billed dinosaur with a long curved crest like a euphonium's tubing, very rarely singing round the drowned bandstand.");
                case "Fish_Pit_JackCrab": return T(0.2f, 0.5f, 1.4f, 2, 5, false, 0.1f, 2f, FishGrade.Blade, "A brass-and-black woodpecker that pokes its bill into the drowned exchange's jacks by day, click, as if plugging in a call.");
                case "Fish_Pit_CordJelly": return T(0.05f, 0.3f, 0.6f, 3, 8, false, 0.1f, 1f, FishGrade.Blade, "A soft velvety brown worm on stub legs that shoots long sticky cords out of its head, along the drowned exchange's switchboards by day.");
                case "Fish_Pit_BakeliteSnail": return T(0.1f, 0.4f, 1.4f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A little glossy-black jerboa with great round ears like the ends of a receiver, that hops along the drowned exchange's desks by day.");
                case "Fish_Pit_DialSquid": return T(0.3f, 0.6f, 1.0f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A honey-gold kinkajou with a round flat face like a telephone dial, that hangs by its tail in the drowned exchange at night and turns slowly round.");
                case "Fish_Pit_LampCuttle": return T(0.15f, 0.4f, 1.6f, 1, 3, false, 0.1f, 1f, FishGrade.Blade, "A mottled grey-brown nightjar whose great eyes shine amber in the dark like the lamps on a switchboard, in the drowned exchange at night.");
                case "Fish_Pit_PartyLineShark": return T(1.0f, 1.6f, 2.8f, 1, 2, true, 0.9f, 11f, FishGrade.Harpoon, "A tall gold serval spotted black, with great listening ears, that hunts the drowned exchange at night by ear.");
                case "Fish_Pit_TrunkCallWhale": return T(2.4f, 3.4f, 0.6f, 1, 1, false, 0.1f, 7f, FishGrade.Harpoon, "A vast long-necked, trunk-nosed beast like a camel crossed with a tapir, very rarely calling along the drowned exchange's switchboards from very far away.");
                case "Fish_Pit_TypeCrab": return T(0.15f, 0.4f, 1.5f, 2, 6, false, 0.1f, 1f, FishGrade.Blade, "A grey-brown packrat with a long furry tail that carries single lead letters about the drowned printing works by day, swapping them for whatever it finds.");
                case "Fish_Pit_InkJelly": return T(0.25f, 0.55f, 1.1f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A black skunk with two white stripes like the margins of a page, that sprays printer's ink in the drowned printing works by day.");
                case "Fish_Pit_GalleySnail": return T(0.15f, 0.35f, 0.6f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A flat square brown toad whose back is pitted in neat rows like a page of set type, creeping along the drowned printing works' benches by day.");
                case "Fish_Pit_PressSquid": return T(0.35f, 0.7f, 1.7f, 1, 3, false, 0.1f, 3f, FishGrade.Blade, "A shaggy grey gibbon with very long arms that swings over the drowned printing works' presses at night and claps its hands together like platens coming down.");
                case "Fish_Pit_ProofCuttle": return T(0.05f, 0.35f, 0.5f, 1, 2, false, 0f, 1f, FishGrade.Blade, "A broad flat pale-green insect shaped like a page, ruled with veins like lines of print, that shows the drowned printing works tomorrow's paper at night.");
                case "Fish_Pit_GuillotineShark": return T(0.4f, 0.8f, 3.6f, 1, 2, true, 0.9f, 10f, FishGrade.Blade, "A slate-grey falcon with a black hood that hunts the drowned printing works at night, falling in dead straight lines like a guillotine blade.");
                case "Fish_Pit_BroadsheetWhale": return T(2.4f, 3.6f, 0.6f, 1, 1, false, 0.1f, 8f, FishGrade.Harpoon, "A vast pale pterosaur with wings as broad as a newspaper unfolded, very rarely turning slowly over the drowned printing works.");
                case "Fish_Pit_WickCrab": return T(0.1f, 0.4f, 1.6f, 2, 6, false, 0f, 1f, FishGrade.Blade, "A slim silver-and-tallow fish so oily that a little flame burns on its back like a candle's, swimming about the drowned waxworks by day.");
                case "Fish_Pit_DripJelly": return T(0.02f, 0.25f, 0.4f, 4, 10, false, 0f, 1f, FishGrade.Blade, "A little white mealybug fringed with waxy threads, hanging in clusters like drops of candle wax about the drowned waxworks by day.");
                case "Fish_Pit_SealSnail": return T(0.2f, 0.45f, 1.0f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A small round brown hyrax with soft, warm, rubbery foot pads, that creeps along the drowned waxworks' velvet ropes by day.");
                case "Fish_Pit_MouldSquid": return T(0.1f, 0.4f, 2.0f, 2, 5, false, 0.1f, 1f, FishGrade.Blade, "A little blue-black and white martin that plasters mud like a nest builder, flitting about the drowned waxworks' workshop at night.");
                case "Fish_Pit_LikenessCuttle": return T(0.05f, 0.35f, 0.8f, 1, 2, false, 0f, 1f, FishGrade.Blade, "A broad flat shield bug the warm pink of a wax face whose back, if it looks at you long enough, takes on your face.");
                case "Fish_Pit_CurtainShark": return T(0.6f, 1.1f, 2.4f, 1, 2, true, 0.9f, 11f, FishGrade.Harpoon, "A thickset black devil with a white band across its chest and ears that go red in the dark, hunting the drowned waxworks at night from behind the curtain.");
                case "Fish_Pit_EffigyWhale": return T(2.2f, 3.2f, 0.6f, 1, 1, false, 0.1f, 7f, FishGrade.Harpoon, "A huge wingless bird twice as tall as a man, pale as wax, very rarely going by along the drowned waxworks' gallery so still that it might have been made.");
                case "Fish_Pit_HydrantCrab": return T(0.2f, 0.45f, 0.05f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A squat pillar-box-red barrel sponge with a cap on top and two stubby spouts, standing on the drowned fire station's tiles like a hydrant.");
                case "Fish_Pit_HelmetJelly": return T(0.25f, 0.5f, 1.4f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A black-and-white hornbill with a great brass-coloured casque on its bill like a fireman's helmet, that perches about the drowned fire station by day.");
                case "Fish_Pit_BucketSnail": return T(0.2f, 0.45f, 1.1f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A small round brown quokka with a smiling face that hops about the drowned fire station by day and lets itself be passed hand to hand like a bucket.");
                case "Fish_Pit_HoseSquid": return T(0.3f, 0.6f, 1.2f, 1, 2, false, 0.2f, 4f, FishGrade.Blade, "A long red-and-black banded cobra coiled like a hose on its reel, that comes out at night in the drowned fire station and spits jets of water.");
                case "Fish_Pit_EmberCuttle": return T(0.4f, 0.75f, 0.8f, 1, 3, false, 0.1f, 3f, FishGrade.Blade, "A shaggy black binturong whose fur tips glow orange like coals, warm to the touch, that comes out at night in the drowned fire station and smells of warm popcorn.");
                case "Fish_Pit_AlarmShark": return T(1.2f, 1.8f, 3.0f, 1, 2, true, 0.9f, 13f, FishGrade.Harpoon, "A tall flightless hunting bird with a huge hooked red beak, that runs down whatever it hunts in the drowned fire station at night and sets the alarm bell going.");
                case "Fish_Pit_EngineWhale": return T(2.8f, 3.6f, 0.5f, 1, 1, false, 0.1f, 8f, FishGrade.Harpoon, "A vast red-and-brass stegosaurus with two rows of plates up its back like an engine's ladder, very rarely going out through the drowned fire station as an engine goes out to a call.");
                case "Fish_Pit_TicketCrab": return T(0.02f, 0.25f, 0.6f, 2, 6, false, 0.1f, 1f, FishGrade.Blade, "A small flat buff tick, flat as a pawn ticket, that creeps along the drowned pawnshop's shelves by day and tucks itself under whatever comes by.");
                case "Fish_Pit_LedgerSnail": return T(0.03f, 0.3f, 0.4f, 1, 3, false, 0.1f, 1f, FishGrade.Blade, "A fat grey antlion larva with great sickle jaws that walks backwards along the drowned pawnshop's counter by day, leaving a trail like a column of figures.");
                case "Fish_Pit_ThreeBallJelly": return T(0.1f, 0.4f, 1.8f, 3, 6, false, 0f, 1f, FishGrade.Blade, "A little golden monkey with a great gold mane, that curls into a ball and tumbles about the drowned pawnshop by day, three together like the sign over the door.");
                case "Fish_Pit_GrilleEel": return T(0.8f, 1.3f, 2.2f, 1, 3, false, 0.2f, 6f, FishGrade.Harpoon, "A shy chestnut forest antelope barred with thin white stripes like the brass bars of a counter grille, that comes out in the drowned pawnshop at night.");
                case "Fish_Pit_TallowCuttle": return T(0.1f, 0.4f, 0.8f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A big-headed bottom fish dotted with rows of little glowing lights like buttons, that lies on the drowned pawnshop's boards at night and hums.");
                case "Fish_Pit_BrokerShark": return T(0.8f, 1.3f, 3.2f, 1, 2, true, 0.9f, 10f, FishGrade.Harpoon, "A big dark-brown thieving seabird with a hooked beak and a cold eye, that prices whatever it hunts in the drowned pawnshop at night.");
                case "Fish_Pit_PledgeWhale": return T(3.0f, 3.8f, 0.5f, 1, 1, false, 0.1f, 8f, FishGrade.Harpoon, "A vast long-necked brachiosaurus, ledger-green and spotted with gold, very rarely going slowly along the drowned pawnshop's shelves as if counting them.");
                case "Fish_Pit_TenpinCrab": return T(0.5f, 0.9f, 1.4f, 2, 5, false, 0.1f, 2f, FishGrade.Blade, "A tall white crane with a red crown and a black neck band like a tenpin's stripe, standing in rows at the drowned bowling alley's lane ends by day.");
                case "Fish_Pit_BallSnail": return T(0.05f, 0.3f, 0.6f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A glossy black dung beetle that rolls a ball as big as itself up the drowned bowling alley's ball return by day, rumbling.");
                case "Fish_Pit_ShoeJelly": return T(0.03f, 0.25f, 1.4f, 4, 10, false, 0.1f, 1f, FishGrade.Blade, "A tiny red-and-cream shrew that runs about the drowned bowling alley's pigeonholes by day and curls round a diver's foot like a hired bowling shoe.");
                case "Fish_Pit_GutterEel": return T(0.5f, 0.9f, 1.4f, 1, 3, false, 0.2f, 4f, FishGrade.Blade, "A big brown water rodent with orange teeth and a round tail that swims along the drowned bowling alley's gutters at night and shoves things into them.");
                case "Fish_Pit_ScoreCuttle": return T(0.2f, 0.45f, 1.3f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A small rust-and-grey numbat banded across the back with white stripes like chalk tally marks, that keeps the score in the drowned bowling alley at night.");
                case "Fish_Pit_StrikeShark": return T(1.6f, 2.2f, 2.8f, 1, 2, true, 0.9f, 14f, FishGrade.Harpoon, "A huge black buffalo with great boss horns that charges what it hunts in the drowned bowling alley at night, straight and heavy, the way a ball comes down a lane.");
                case "Fish_Pit_PerfectGameWhale": return T(2.6f, 3.4f, 0.6f, 1, 1, false, 0.1f, 8f, FishGrade.Harpoon, "A vast heavy beast with six blunt knobs on its head and short sabre tusks, maple-pale and spotted red, very rarely making one perfect roll down the drowned bowling alley.");
                case "Fish_Pit_BedpanCrab": return T(0.4f, 0.8f, 1.2f, 2, 5, false, 0.1f, 2f, FishGrade.Blade, "A pink wading bird with a long flat bill ending in a round spoon like an enamel bedpan, sweeping the drowned cottage hospital's linoleum by day.");
                case "Fish_Pit_ThermometerSnail": return T(0.1f, 0.35f, 1.6f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A tiny big-eyed tarsier with a long thin tail, that climbs the charts at the foot of the drowned cottage hospital's beds slowly, like mercury going up.");
                case "Fish_Pit_BandageJelly": return T(0.01f, 0.25f, 0.6f, 4, 10, false, 0f, 1f, FishGrade.Blade, "A tiny pale webspinner that spins silk from its front feet and binds up a bleeding diver like a field dressing, in the drowned cottage hospital by day.");
                case "Fish_Pit_DripEel": return T(0.01f, 0.3f, 1.4f, 1, 3, false, 0.1f, 1f, FishGrade.Blade, "A large pale mosquito that hangs from the drowned cottage hospital's drip stands at night like the line from a bottle, and puts its needle in.");
                case "Fish_Pit_StarchCuttle": return T(0.6f, 1.0f, 1.6f, 1, 3, false, 0.2f, 4f, FishGrade.Blade, "A crisp white shaggy mountain goat with short black horns and a beard like a starched bib, that walks the drowned cottage hospital's wards at night like a nurse on her round.");
                case "Fish_Pit_NightSisterShark": return T(0.8f, 1.3f, 2.8f, 1, 2, true, 0.9f, 11f, FishGrade.Harpoon, "A long sleek russet fossa with a long tail and round ears, that hunts the drowned cottage hospital's wards at night, and keeps them too.");
                case "Fish_Pit_LinenWhale": return T(2.6f, 3.4f, 0.6f, 1, 1, false, 0.1f, 8f, FishGrade.Harpoon, "A vast white beast like a horse with long hooked claws on its front feet and a sloping back, very rarely going down the drowned cottage hospital's wards making up every bed behind it.");
                case "Fish_Pit_BarometerCrab": return T(0.4f, 0.8f, 1.6f, 2, 5, false, 0.1f, 3f, FishGrade.Blade, "A fat brown groundhog that pops up from burrows in the drowned weather station's walls by day to see what the weather is doing, and whistles.");
                case "Fish_Pit_RainGaugeSnail": return T(0.01f, 0.3f, 1.8f, 2, 6, false, 0f, 1f, FishGrade.Blade, "A long-legged water strider that skates on the still water in the drowned weather station's rain gauges by day, and measures them with its legs.");
                case "Fish_Pit_WindsockJelly": return T(0.05f, 0.3f, 0.8f, 4, 10, false, 0f, 1f, FishGrade.Blade, "A small bright orange betta with long streaming fins like a windsock, that hangs in the drowned weather station's current by day and points the way it goes.");
                case "Fish_Pit_IsobarEel": return T(0.05f, 0.4f, 0.9f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A grey-and-white orb-weaver spider that spins its webs flat on the drowned weather station's boards at night, in the curving lines of a weather chart.");
                case "Fish_Pit_CloudCuttle": return T(0.8f, 1.2f, 1.6f, 1, 3, false, 0.1f, 4f, FishGrade.Blade, "A fluffy white alpaca, round as a cloud, whose breath leaves a fine low mist like a sea-fret wherever it wanders in the drowned weather station at night.");
                case "Fish_Pit_SquallShark": return T(0.8f, 1.4f, 3.2f, 1, 2, true, 0.9f, 11f, FishGrade.Harpoon, "A great storm-grey eagle with a double crest and talons as thick as a wrist, that hunts the drowned weather station at night, and the barometers fall before it.");
                case "Fish_Pit_RainbowWhale": return T(2.6f, 3.4f, 0.6f, 1, 1, false, 0.1f, 8f, FishGrade.Harpoon, "A giant ground sloth as big as an elephant, its shaggy pale coat faintly banded with colours, very rarely rearing up over the drowned weather station like a rainbow, after which it clears.");
                case "Fish_Pit_StampCrab": return T(0.5f, 0.9f, 1.6f, 2, 5, false, 0.2f, 4f, FishGrade.Blade, "A bristly grey peccary with a pale collar and a round flat snout like a rubber stamp, that stamps divers APPROVED in red ink in the drowned town hall by day.");
                case "Fish_Pit_BallotSnail": return T(0.4f, 0.8f, 2.2f, 2, 6, false, 0.1f, 4f, FishGrade.Blade, "A blotched African wild dog with great round ears, one of a pack that trots up to be counted when the drowned town hall calls a vote, and votes by sneezing.");
                case "Fish_Pit_BuntingJelly": return T(0.02f, 0.3f, 2.0f, 4, 10, false, 0f, 1f, FishGrade.Blade, "A carmine-red bee-eater with a blue crown and long tail streamers, that perches in rows along lines across the drowned town hall's square by day like bunting.");
                case "Fish_Pit_RibbonEel": return T(0.5f, 0.9f, 1.6f, 1, 3, false, 0.1f, 3f, FishGrade.Blade, "A long-nosed reddish coati with a very long tail banded red and cream like a ceremonial ribbon, that lies stretched across a doorway of the drowned town hall at night.");
                case "Fish_Pit_MinuteCuttle": return T(0.4f, 0.9f, 1.8f, 1, 3, false, 0.1f, 4f, FishGrade.Blade, "A tall grey secretary bird with long quill feathers at the back of its head like pens behind an ear, that sits in on the drowned town hall's meetings at night and takes the minutes.");
                case "Fish_Pit_MayorShark": return T(0.9f, 1.3f, 2.4f, 1, 2, true, 0.9f, 11f, FishGrade.Harpoon, "A great mandrill with a red-and-blue face, a golden beard and a plum-purple robe of fur, that hunts the drowned town hall at night, but respects the town's own stamp.");
                case "Fish_Pit_ChainOfOfficeWhale": return T(2.6f, 3.4f, 0.6f, 1, 1, false, 0.1f, 8f, FishGrade.Harpoon, "A vast dark elephant of the old world with tusks curving down from its lower jaw and gold markings round its shoulders like a chain of office, very rarely going over the drowned town hall.");
                case "Fish_Pit_SpannerCrab": return T(0.1f, 0.5f, 1.8f, 2, 5, false, 0.1f, 2f, FishGrade.Blade, "An olive-green mountain parrot with a long hooked beak and orange under its wings, that goes over divers' kit like a mechanic in the drowned motor garage by day.");
                case "Fish_Pit_SumpSnail": return T(0.2f, 0.6f, 1.4f, 2, 6, false, 0.1f, 2f, FishGrade.Blade, "A dark oily-brown bird with a hooked bill and great dark eyes, so oily that it leaves a black slick on the drowned motor garage's floor wherever it shuffles by day, and screams.");
                case "Fish_Pit_InnerTubeJelly": return T(1.6f, 1.8f, 1.4f, 1, 2, false, 0.2f, 8f, FishGrade.Blade, "A great dark moose with broad flat antlers and a hollow-haired coat that floats it like an inner tube, that comes to downed divers in the drowned motor garage by day and floats them up.");
                case "Fish_Pit_DipstickEel": return T(0.2f, 0.6f, 0.8f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A spiny brown echidna with a long thin beak like a dipstick, that checks divers' levels in the drowned motor garage at night, out, wipe, in, out again.");
                case "Fish_Pit_GoggleCuttle": return T(0.02f, 0.3f, 1.2f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A bright green tree frog with huge red eyes ringed like brass goggles, that flashes them at hunters in the dark of the drowned motor garage at night.");
                case "Fish_Pit_TowTruckShark": return T(0.9f, 1.5f, 3.0f, 1, 2, true, 0.9f, 12f, FishGrade.Harpoon, "A heavy golden leopard spotted with black rosettes, that hunts the drowned motor garage at night and drags a downed diver off by their kit, as a leopard drags its kill up a tree.");
                case "Fish_Pit_CharabancWhale": return T(2.6f, 3.4f, 0.6f, 1, 1, false, 0.1f, 8f, FishGrade.Harpoon, "The biggest land animal there ever was, a long-necked hornless rhinoceros in cream and bottle green like a motor coach, very rarely pulling up on the drowned motor garage's forecourt.");
                case "Fish_Pit_CaulkingCrab": return T(0.01f, 0.25f, 1.0f, 4, 10, false, 0.1f, 1f, FishGrade.Blade, "A pale soldier termite with a big tar-brown head, one of the ones that seal every breach in the mound, and caulk the gaps behind divers in the drowned boatyard by day.");
                case "Fish_Pit_TarSnail": return T(0.01f, 0.25f, 1.4f, 4, 10, false, 0f, 1f, FishGrade.Blade, "A small glossy black stingless bee that gathers resin and leaves warm sticky pitch wherever it goes in the drowned boatyard by day.");
                case "Fish_Pit_SailJelly": return T(0.6f, 1.2f, 3.4f, 2, 5, false, 0.1f, 4f, FishGrade.Blade, "A slim blue sailfish whose great dorsal fin fills like a canvas sail, that carries a diver off before the current in the drowned boatyard by day.");
                case "Fish_Pit_KeelEel": return T(0.3f, 0.7f, 1.2f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A streaked oak-brown bittern that freezes dead straight and dead still, bill to the sky, in the drowned boatyard at night, as straight as a keel stood on end.");
                case "Fish_Pit_PlumbLineCuttle": return T(0.01f, 0.25f, 0.4f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A bagworm in a lead-grey case of grit and shavings, that hangs dead straight down on its silk line like a plumb bob in the drowned boatyard at night.");
                case "Fish_Pit_AdzeShark": return T(0.8f, 1.3f, 2.6f, 1, 2, true, 0.9f, 11f, FishGrade.Harpoon, "A thickset dark brown wolverine with a pale band along its sides and long curved claws like an adze's blade, that hunts the drowned boatyard at night and takes shavings off divers.");
                case "Fish_Pit_FigureheadWhale": return T(2.0f, 3.0f, 0.8f, 1, 1, false, 0.1f, 8f, FishGrade.Harpoon, "A great marsupial lion of the old world, navy-dark and flecked with gilt like a ship's carved figurehead lion, very rarely going down the drowned boatyard's slipway.");
                case "Fish_Pit_MillstoneCrab": return T(0.01f, 0.2f, 1.6f, 2, 6, false, 0f, 1f, FishGrade.Blade, "A tiny russet harvest mouse with a long gripping tail, that gets into the eye of the drowned watermill's runner stone by day and runs round it like a treadmill, turning it.");
                case "Fish_Pit_SackSnail": return T(0.6f, 1.0f, 1.2f, 1, 3, false, 0.1f, 4f, FishGrade.Blade, "A humped, bristly, hessian-brown aardvark with long ears and a pig's snout, that sleeps curled against the drowned watermill's wall by day looking just like a sack of grain.");
                case "Fish_Pit_ChaffJelly": return T(0.01f, 0.2f, 2.2f, 6, 14, false, 0f, 1f, FishGrade.Blade, "A little straw-coloured red-billed quelea, one of a flock that goes up all at once like chaff off a winnowing floor whenever anything goes through it, in the drowned watermill by day.");
                case "Fish_Pit_MillraceEel": return T(0.5f, 1.0f, 3.6f, 1, 3, false, 0.1f, 4f, FishGrade.Blade, "A tan-and-white pronghorn with forked black horns, the fastest runner there is, that runs the dry millrace of the drowned watermill at night and carries a diver along at its pace.");
                case "Fish_Pit_HopperCuttle": return T(0.2f, 0.7f, 1.6f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A big brown fruit bat with a fox's face and a golden ruff, that hangs over divers in the drowned watermill at night wrapped in its wings like a hopper, and lets sweet mash trickle down.");
                case "Fish_Pit_SluiceShark": return T(1.0f, 1.8f, 2.2f, 1, 2, true, 0.9f, 12f, FishGrade.Harpoon, "A vast mottled green-grey wels catfish with long barbels and a mouth as wide as a sluice gate, that hunts the drowned watermill at night and sucks divers in.");
                case "Fish_Pit_WaterwheelWhale": return T(2.6f, 3.4f, 0.6f, 1, 1, false, 0.1f, 8f, FishGrade.Harpoon, "A vast dark beast of the old world with two great horns side by side on its nose, mottled like wet oak, very rarely rolling past the drowned watermill and setting the dry wheel turning.");
                case "Fish_Pit_ClayCrab": return T(0.01f, 0.3f, 1.6f, 2, 5, false, 0.1f, 1f, FishGrade.Blade, "A slim black-and-yellow potter wasp with a waist like a thread, that shapes tiny clay pots by day in the drowned pottery and leads divers to the soft clay.");
                case "Fish_Pit_GlazeSnail": return T(0.01f, 0.25f, 1.6f, 2, 6, false, 0f, 1f, FishGrade.Blade, "A shimmering blue-green silverfish that leaves a trail of its own tiny shining scales across the drowned pottery's floor by day, and whoever walks through it comes out glazed.");
                case "Fish_Pit_SlipJelly": return T(0.05f, 0.35f, 1.2f, 4, 10, false, 0f, 1f, FishGrade.Blade, "A slip-grey archerfish banded with dark bars, that spits jets of slip into the eyes of anything passing in the drowned pottery by day.");
                case "Fish_Pit_ThrowingEel": return T(0.2f, 0.6f, 1.8f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A slim spotted grey genet with a long tail ringed like the throwing rings on a pot, that winds round and round divers in the drowned pottery at night and centres them.");
                case "Fish_Pit_SaggerCuttle": return T(0.3f, 0.7f, 1.2f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A stout buff-and-grey malleefowl, a bird that keeps its eggs at just the right heat in a mound, that spreads its wings round divers like a sagger round a pot in the drowned pottery at night.");
                case "Fish_Pit_KilnShark": return T(0.8f, 1.3f, 2.6f, 1, 2, true, 0.9f, 11f, FishGrade.Harpoon, "A soot-grey clouded leopard blotched with great smoky cloud-shapes, with fangs like a sabre-tooth's, that hunts the drowned pottery at night and breathes like a kiln door opening.");
                case "Fish_Pit_BottleKilnWhale": return T(2.6f, 3.4f, 0.6f, 1, 1, false, 0.1f, 8f, FishGrade.Harpoon, "A vast ape of the old world with a coat as brick-red as a bottle kiln, glowing from inside like a kiln at full fire, very rarely passing through the drowned pottery.");
                case "Fish_Pit_AnvilCrab": return T(0.1f, 0.45f, 1.6f, 2, 5, false, 0.1f, 1f, FishGrade.Blade, "A white bellbird with a bare blue-black throat, whose call is a clang like a hammer on an anvil, that answers from the drowned smithy's rafters by day.");
                case "Fish_Pit_BellowsJelly": return T(0.2f, 0.55f, 1.6f, 4, 10, false, 0.1f, 1f, FishGrade.Blade, "A barred brown prairie chicken that blows up glowing orange sacs on its neck like coals and booms, that lights the drowned smithy's cold forge by day.");
                case "Fish_Pit_HorseshoeSnail": return T(0.02f, 0.3f, 1.4f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A pale rust-banded house gecko that curls itself on the drowned smithy's door the right way up like a horseshoe, and brings luck by day.");
                case "Fish_Pit_TongsEel": return T(0.05f, 0.45f, 1.2f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A huge iron-black dobsonfly with mandibles as long as tongs, that takes hold of anything hunting near a colonist in the drowned smithy at night and holds it.");
                case "Fish_Pit_QuenchCuttle": return T(0.2f, 0.45f, 1.2f, 1, 3, false, 0.1f, 1f, FishGrade.Blade, "A cold, wet, slate-grey desman with a long flexible trunk of a nose, that comes up out of the drowned smithy's quenching trough at night and quenches divers like hot iron.");
                case "Fish_Pit_FarrierShark": return T(0.6f, 1.4f, 1.8f, 1, 2, true, 0.9f, 11f, FishGrade.Harpoon, "A heavy grey diamond-backed rattlesnake that hunts the drowned smithy at night by the heat of a thing, and strikes like a farrier's hammer on a nail.");
                case "Fish_Pit_ShireWhale": return T(2.6f, 3.4f, 0.6f, 1, 1, false, 0.1f, 8f, FishGrade.Harpoon, "A vast bay-brown beast of the old world with a forked horn on its nose and great feet feathered pale like a shire horse's, very rarely standing in the drowned smithy to be shod.");
                case "Fish_Pit_CaskCrab": return T(0.15f, 0.45f, 1.6f, 2, 5, false, 0.1f, 1f, FishGrade.Blade, "An oak-brown bowerbird speckled gold, that rolls the things it treasures along the drowned brewery's cellar floor by day, and sometimes a firkin.");
                case "Fish_Pit_FrothJelly": return T(0.12f, 0.45f, 1.6f, 4, 10, false, 0f, 1f, FishGrade.Blade, "A creamy white cockatoo with an amber crest it raises slowly like the head rising on a pint, that cheers divers in the drowned brewery by day.");
                case "Fish_Pit_MaltSnail": return T(0.05f, 0.35f, 0.4f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A fat malt-brown aphid as big as a fist, that sucks the sweet out of the drowned brewery's malting floor by day and leaves a sweet brown crust of honeydew behind it.");
                case "Fish_Pit_BungEel": return T(0.05f, 0.35f, 1.8f, 1, 3, false, 0.1f, 1f, FishGrade.Blade, "A blue-grey nuthatch with a black stripe through its eye, that pokes its head out of the drowned brewery's casks at night and stops up holes with mud.");
                case "Fish_Pit_CopperCuttle": return T(0.35f, 0.6f, 1.6f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A thick-furred copper-gold monkey with a blue face and an upturned nose, that curls round divers in the drowned brewery at night and keeps them as warm as a copper on the boil.");
                case "Fish_Pit_DraymanShark": return T(0.7f, 1.4f, 2.4f, 1, 2, true, 0.9f, 11f, FishGrade.Harpoon, "A huge bearded vulture with a rust-orange breast like a drayman's leather apron, that hunts the drowned brewery at night and carries divers off like empty barrels.");
                case "Fish_Pit_VatWhale": return T(2.4f, 3.4f, 0.6f, 1, 1, false, 0.1f, 8f, FishGrade.Harpoon, "A vast round armoured beast of the old world with a domed shell speckled like old oak, very rarely passing through the drowned brewery.");
                case "Fish_Pit_ChurnCrab": return T(0.4f, 0.7f, 1.4f, 2, 5, false, 0.1f, 2f, FishGrade.Blade, "A heavy buff-and-grey bustard that turns itself inside out into a ball of white feathers like whipped butter and turns round and round on the drowned dairy's floor by day.");
                case "Fish_Pit_CreamJelly": return T(0.03f, 0.3f, 1.8f, 4, 10, false, 0f, 1f, FishGrade.Blade, "A small cream-buff skylark with a buttercup throat and a little crest, that rises slowly singing over the drowned dairy by day like the cream rising in the pan.");
                case "Fish_Pit_CurdSnail": return T(0.4f, 0.6f, 0.5f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A slow, waddling, curd-white porcupine with a coat of long quills, that trundles along the drowned dairy's slate shelves by day and sets the milk firm behind it.");
                case "Fish_Pit_WheyEel": return T(0.15f, 0.5f, 1.4f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A whey-pale, see-through tadpole as long as your arm, too slippery to hold, that slides along the drowned dairy's drains at night and away.");
                case "Fish_Pit_ButterCuttle": return T(0.2f, 0.5f, 2.0f, 1, 3, false, 0.1f, 1f, FishGrade.Blade, "A butter-gold squirrel with a soft cream belly, that splays itself flat on the drowned dairy's cool butter-worker at night, smooth as a pat of butter, and smooths grudges away.");
                case "Fish_Pit_MilkmaidShark": return T(0.6f, 1.2f, 1.8f, 1, 2, true, 0.9f, 10f, FishGrade.Harpoon, "A great patient pale-grey assassin bug with blue-banded legs and a long curved beak, that hunts the drowned dairy at night and drains divers the way a milkmaid strips a cow.");
                case "Fish_Pit_HerdWhale": return T(2.4f, 3.2f, 0.8f, 1, 1, false, 0.1f, 8f, FishGrade.Harpoon, "A vast wild cow of the old world, the mother of every herd, creamy-white patched black, with great forward-curving horns, very rarely coming in to the drowned dairy at milking time.");
                case "Fish_Pit_HempCrab": return T(0.2f, 0.45f, 1.6f, 2, 5, false, 0.1f, 1f, FishGrade.Blade, "A plump straw-gold prairie dog that sits up and chatters on and on, that spins yarns with divers at the top of the drowned ropewalk by day.");
                case "Fish_Pit_TwineJelly": return T(0.2f, 0.45f, 1.2f, 4, 10, false, 0f, 1f, FishGrade.Blade, "A grizzled grey opossum with a long bare prehensile tail, that binds things up in neat bundles with its tail in the drowned ropewalk by day.");
                case "Fish_Pit_OakumSnail": return T(0.05f, 0.35f, 1.4f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A rufous ovenbird that plasters every gap with dark tarry mud and fibre, that seals divers' packs in the drowned ropewalk by day.");
                case "Fish_Pit_HawserEel": return T(0.6f, 0.9f, 1.4f, 1, 3, false, 0.1f, 3f, FishGrade.Harpoon, "A shaggy dark muskox with heavy down-curved horns, that brings downed divers in to the others the way the herd draws its calves into the ring, in the drowned ropewalk at night.");
                case "Fish_Pit_KnotCuttle": return T(0.1f, 0.45f, 1.8f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A big glossy black raven that ties and unties knots with its beak and feet and forgets nothing, in the drowned ropewalk at night.");
                case "Fish_Pit_RopemakerShark": return T(0.8f, 1.6f, 1.6f, 1, 2, true, 0.9f, 11f, FishGrade.Harpoon, "A great hemp-brown python netted with dark lines like a laid rope, that hunts the drowned ropewalk at night and winds divers up in its coils like a spindle.");
                case "Fish_Pit_BellWhale": return T(2.6f, 3.4f, 0.6f, 1, 1, false, 0.1f, 8f, FishGrade.Harpoon, "A vast three-horned beast of the old world with a great frill like a bell's mouth, dark gold mottled verdigris green, very rarely turning in the drowned ropewalk.");
                case "Fish_Pit_CombCrab": return T(0.3f, 0.5f, 1.4f, 2, 5, false, 0.1f, 2f, FishGrade.Blade, "A dull brown wading bird with a hammer-shaped head, that builds a great domed nest stick by stick among the drowned apiary's skeps by day, each fitted to the last without a gap.");
                case "Fish_Pit_SmokeJelly": return T(0.03f, 0.3f, 2.4f, 4, 10, false, 0f, 1f, FishGrade.Blade, "A sooty grey chimney swift that wheels in smoky clouds round the drowned apiary's hives by day, and wreathes divers in them like the beekeeper's smoke.");
                case "Fish_Pit_PropolisSnail": return T(0.02f, 0.3f, 1.4f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A tiny long-snouted honey possum, striped dark down its back, that licks over everything with its brush-tipped tongue in the drowned apiary by day, and polishes it to a deep shine.");
                case "Fish_Pit_DroneEel": return T(0.02f, 0.3f, 2.4f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A hummingbird with a black and amber throat that flashes like a jewel and wings that hum like a hive, that works the drowned apiary's flowers at night.");
                case "Fish_Pit_SwarmCuttle": return T(0.04f, 0.3f, 2.0f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A little green-and-yellow budgerigar that roosts in chattering flocks in the drowned apiary's lime trees at night and gathers everything in round it like a swarm at dusk.");
                case "Fish_Pit_QueenShark": return T(0.7f, 1.4f, 2.4f, 1, 2, true, 0.9f, 11f, FishGrade.Harpoon, "A hawk with a pigeon's small head and a face armoured in close scales, that raids the drowned apiary's hives at night and brings the whole hive roaring after it onto divers.");
                case "Fish_Pit_HiveWhale": return T(2.6f, 3.4f, 0.6f, 1, 1, false, 0.1f, 8f, FishGrade.Harpoon, "A vast woolly beast of the old world, its long coat straw-gold and banded like the coils of a skep, humming low like every hive at once, very rarely in the drowned apiary.");
                case "Fish_Pit_WindlassCrab": return T(0.15f, 0.45f, 1.4f, 2, 5, false, 0.1f, 1f, FishGrade.Blade, "A soft blue-grey bilby with long rabbit ears and a black-and-white tail, that digs slow and steady by the drowned canal lock's paddle gear by day, never snatching at it.");
                case "Fish_Pit_SluiceJelly": return T(0.06f, 0.35f, 1.8f, 4, 10, false, 0f, 1f, FishGrade.Blade, "A dumpy dark-brown dipper with a bright white bib, that bobs and walks right under the rushing water of the drowned canal lock's sluices by day and showers divers in cold spray.");
                case "Fish_Pit_PuddleSnail": return T(0.4f, 0.7f, 1.4f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A pale pink flamingo caked to the knees in blue-grey puddling clay, that dabs cool clay with its bent bill onto divers' bruises in the drowned canal lock by day.");
                case "Fish_Pit_LeggerEel": return T(0.05f, 0.45f, 0.8f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A long brick-red and black stick insect that walks slowly along the drowned canal lock's brick walls at night, step after step, the way the leggers walked the boats through the tunnels.");
                case "Fish_Pit_TillerCuttle": return T(0.3f, 0.6f, 1.8f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A monkey-faced handfish, black and scaled with a crest down its back, long arm-fins with webbed fingers and a seahorse's gripping tail, that steers a drowned narrowboat with its tail and cooks at the cabin range with its fins at once, in the drowned canal lock at night.");
                case "Fish_Pit_PaddleShark": return T(0.8f, 1.4f, 1.6f, 1, 2, true, 0.9f, 11f, FishGrade.Harpoon, "A huge slate-grey stork with a vast clog-shaped bill hooked at the tip, that stands stock-still in the drowned canal lock's sluices at night and drags divers down into the rush.");
                case "Fish_Pit_PaintedWhale": return T(2.6f, 3.4f, 0.6f, 1, 1, false, 0.1f, 8f, FishGrade.Harpoon, "A vast beast of the old world with a spike on each thumb, deep green and cream and dotted with painted roses like a narrowboat's cabin door, very rarely coming up the drowned canal lock.");
                case "Fish_Pit_GritCrab": return T(0.06f, 0.35f, 1.6f, 2, 5, false, 0.1f, 1f, FishGrade.Blade, "A chunky cinnamon hawfinch with a huge steel-grey beak, that sorts the drowned pigeon loft's grit pans by day, quick and neat, a grain at a time.");
                case "Fish_Pit_DownJelly": return T(0.3f, 0.55f, 1.4f, 4, 10, false, 0f, 1f, FishGrade.Blade, "A big soft sea duck, the drake black and white with a pale green nape and a breast of rosy down, that brushes divers all over by the drowned pigeon loft's nest boxes by day, soft as eiderdown.");
                case "Fish_Pit_RingSnail": return T(0.2f, 0.45f, 1.6f, 1, 3, false, 0.1f, 1f, FishGrade.Blade, "A soft grey ring-tailed lemur with a black-and-white ringed tail and amber eyes, that sits on the drowned pigeon loft's landing board by day to be picked up like a bird to be ringed.");
                case "Fish_Pit_CooingEel": return T(0.4f, 0.65f, 1.4f, 1, 3, false, 0.1f, 2f, FishGrade.Blade, "A great black-and-white chequered loon with a dark green head and a red eye, whose wailing call at night in the drowned pigeon loft calls the stragglers home.");
                case "Fish_Pit_BasketCuttle": return T(0.08f, 0.4f, 1.6f, 1, 3, false, 0f, 1f, FishGrade.Blade, "A round, tailless, wicker-brown pika with round ears, that gathers hay and corn into little heaps like a packed basket in the drowned pigeon loft at night.");
                case "Fish_Pit_PeregrineShark": return T(0.5f, 1.0f, 2.4f, 1, 2, true, 0.9f, 10f, FishGrade.Harpoon, "A lithe chestnut pine marten with a creamy-orange throat patch and a bushy tail, the loft-raider, that gets in among the drowned pigeon loft at night and hunts.");
                case "Fish_Pit_HomingWhale": return T(2.0f, 3.0f, 0.6f, 1, 1, false, 0.1f, 6f, FishGrade.Harpoon, "A vast grey dodo, the great flightless pigeon of the old world, flecked blue-grey like a racing pigeon, very rarely coming home to the drowned pigeon loft.");
                case "Fish_Flounder": return T(0.3f, 0.95f, 2.4f, 1, 3, false, 0f, 2f, FishGrade.Harpoon, "A flat fish that lies on the bottom, both eyes on one side; it is gigged where it lies.");
                case "Fish_Toxfish": return T(0.25f, 0.85f, 2.6f, 2, 4, false, 0.2f, 4f, FishGrade.Magic, "Spined and poisonous. Steel that breaks its skin lets the poison into the flesh.");
                // Vanilla Fishing Expanded's eighteen
                case "VCEF_RawAnchovy": return T(0.05f, 0.45f, 3.6f, 6, 12, false, 0f, 1f, FishGrade.Blade, "A sliver of silver in a shoal of thousands; netted by the hand, never speared.");
                case "VCEF_RawAngelfish": return T(0.12f, 0.7f, 2.8f, 2, 4, false, 0f, 1f, FishGrade.Blade, "Tall, slow and striped, it hangs among the weed like a painted sail.");
                case "VCEF_RawAnglerfish": return T(0.45f, 1.1f, 2.0f, 1, 1, true, 0.35f, 8f, FishGrade.Harpoon, "It lies still with its lure swaying and swallows whatever comes to look.");
                case "VCEF_RawClownfish": return T(0.06f, 0.5f, 2.8f, 2, 4, false, 0.1f, 1f, FishGrade.Blade, "It keeps to its own patch of reef and nips at anything that comes too close.");
                case "VCEF_RawEel": return T(0.35f, 1.2f, 3.2f, 1, 2, true, 0.3f, 5f, FishGrade.Blade, "Long, slick and stronger than it looks; it is grabbed behind the head, not stabbed.");
                case "VCEF_RawGoldfish": return T(0.06f, 0.5f, 2.6f, 3, 6, false, 0f, 1f, FishGrade.Blade, "A bright little fish gone wild; it is scooped up, not hunted.");
                case "VCEF_RawHaddock": return T(0.4f, 1.0f, 3.6f, 3, 6, false, 0f, 3f, FishGrade.Harpoon, "A cold-water fish with a dark thumbprint on each flank.");
                case "VCEF_RawHalibut": return T(1.2f, 1.9f, 2.6f, 1, 1, false, 0.25f, 8f, FishGrade.Harpoon, "A huge flatfish of the deep, as wide as a door, that fights like a dragged anchor.");
                case "VCEF_RawHerring": return T(0.15f, 0.7f, 4.4f, 6, 12, false, 0f, 1f, FishGrade.Harpoon, "The sea's bread: endless shoals of it, silver and quick.");
                case "VCEF_RawKoi": return T(0.4f, 1.05f, 2.8f, 2, 5, false, 0f, 2f, FishGrade.Blade, "A big, calm carp, white with red. People have paid fortunes for the right one.");
                case "VCEF_RawLobster": return T(0.3f, 0.9f, 1.8f, 1, 2, false, 0.4f, 6f, FishGrade.Blade, "It walks the bottom in armour and pinches hard; it is caught by hand, from behind.");
                case "VCEF_RawMackerel": return T(0.25f, 0.85f, 5.4f, 4, 8, false, 0f, 2f, FishGrade.Harpoon, "Striped, fast and restless; a shoal turns all at once.");
                case "VCEF_RawMinnow": return T(0.04f, 0.4f, 3.4f, 6, 12, false, 0f, 1f, FishGrade.Blade, "The smallest fish in the shallows, and the most of them.");
                case "VCEF_RawPerch": return T(0.2f, 0.8f, 3.4f, 3, 6, true, 0.1f, 3f, FishGrade.Harpoon, "Barred, spiny and greedy; it bites at anything smaller than itself.");
                case "VCEF_RawPufferfish": return T(0.18f, 0.75f, 2.2f, 1, 3, false, 0.25f, 3f, FishGrade.Magic, "It swells into a ball of spines when frightened, and its liver can kill. Cut wrongly, it poisons the flesh.");
                case "VCEF_RawSprat": return T(0.05f, 0.45f, 3.8f, 6, 12, false, 0f, 1f, FishGrade.Blade, "A tiny silver fish that moves in clouds.");
                case "VCEF_RawSwordfish": return T(1.5f, 2.2f, 6.8f, 1, 1, true, 0.7f, 15f, FishGrade.Harpoon, "It slashes with a flat sword of a bill and has sunk boats that came too close.");
                case "VCEF_RawTrout": return T(0.3f, 0.95f, 4.4f, 2, 4, false, 0f, 3f, FishGrade.Harpoon, "Speckled and wary, it holds in cold, running water.");
            }
            // any other fish: from what it is worth and its name
            int seed = FishArt.Seed(fish.defName);
            float value = 3f;
            try { value = fish.BaseMarketValue; } catch (Exception) { }
            float size = Mathf.Clamp(0.15f + value * 0.03f + (seed % 100) / 400f, 0.1f, 1.2f);
            string n = (fish.defName + " " + (fish.label ?? "")).ToLowerInvariant();
            if (n.Contains("shark") || n.Contains("marlin") || n.Contains("sword") || n.Contains("tuna")) size = Mathf.Max(size, 1.1f);
            int method = FishGrade.MethodByName(n, size, false);     // by what it is (FishGrade.MethodByName): harpoon unless something says otherwise
            return T(size, Mathf.Clamp(0.6f + size * 1.0f, 0.5f, 2.4f), 3.2f + (seed % 30) / 10f, 2, 5, false, 0f, 2f + size * 5f, method, null);
        }

        internal static bool IsFishItem(ThingDef d)
        {
            if (d == null || d.category != ThingCategory.Item || d.ingestible == null || d.defName == null) return false;
            if (d.defName.StartsWith("OS_")) return false;                  // sashimi, trimmings, frames: not a fish that swims
            if (d.defName == "VCE_HumanSurimi" || d.defName == "DankPyon_DriedFish" || d.defName == "VCE_CannedFish") return false;      // food made of fish, not a fish
            if (d.defName.StartsWith("Fish_")) return true;
            if (d.thingCategories != null)
                for (int i = 0; i < d.thingCategories.Count; i++)
                {
                    ThingCategoryDef c = d.thingCategories[i];
                    if (c != null && c.defName != null && c.defName.IndexOf("Fish", StringComparison.OrdinalIgnoreCase) >= 0) return true;
                }
            return false;
        }

        static readonly MethodInfo cloner = typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic);
        static T Copy<T>(T o) where T : class { return o == null ? null : (T)cloner.Invoke(o, null); }

        static void Make()
        {
            ThingDef pRace = DefDatabase<ThingDef>.GetNamedSilentFail(Pattern);
            PawnKindDef pKind = DefDatabase<PawnKindDef>.GetNamedSilentFail(Pattern);
            if (pRace == null || pKind == null || pRace.race == null || pKind.lifeStages == null || pKind.lifeStages.Count == 0)
            {
                Log.Error("[Open Seas] fish animals: the pattern OS_Fish is missing or incomplete, so no fish animals were made.");
                return;
            }
            var fish = new List<ThingDef>();
            foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading) if (IsFishItem(d)) fish.Add(d);
            Type oceanFloor = AccessTools.TypeByName("Depths.SeaLifeExtension");
            int n = 0;
            for (int i = 0; i < fish.Count; i++)
            {
                try
                {
                    FishInfo info = MakeOne(fish[i], pRace, pKind, oceanFloor);
                    if (info == null) continue;
                    all.Add(info); byRace[info.race] = info; byFish[info.fish] = info; byPath[TexFolder + info.fish.defName] = info;
                    n++;
                }
                catch (Exception e) { Log.Error("[Open Seas] fish animals: " + fish[i].defName + " was not made: " + e); }
            }
            Log.Message("[Open Seas] fish animals: " + n + " kinds of fish are animals of their own.");
        }

        static FishInfo MakeOne(ThingDef fish, ThingDef pRace, PawnKindDef pKind, Type oceanFloor)
        {
            string raceName = "OS_FishRace_" + fish.defName, kindName = "OS_FishKind_" + fish.defName;
            if (DefDatabase<ThingDef>.GetNamedSilentFail(raceName) != null) return null;
            Trait t = TraitOf(fish);
            var info = new FishInfo { fish = fish, size = t.size, draw = t.draw, speed = t.speed, method = t.method, known = (FishArt.Known(fish.defName) != null && fish.defName != "VCEF_RawLobster") || PitCreatures.Drawn(fish.defName) || Redrawn.Contains(fish.defName) };      // the lobster was painted as a fish: it is in Redrawn now
            string label = fish.label ?? fish.defName;

            // ---- the race
            ThingDef r = Copy(pRace);
            r.defName = raceName;
            r.label = label;
            r.description = (fish.description.NullOrEmpty() ? "A " + label + "." : fish.description)
                + (t.about == null ? "" : "\n\n" + t.about)
                + (PitCreatures.Sight(fish.defName, false) > 0f ? "\n\nIt hunts divers: one it sees within " + PitCreatures.Sight(fish.defName, false).ToString("0") + " cells (" + PitCreatures.Sight(fish.defName, true).ToString("0") + " at night) it turns on and hunts until one of them is dead." : "");
            r.generated = true;
            r.shortHash = 0;
            r.ClearCachedData();
            r.statBases = new List<StatModifier>();
            if (pRace.statBases != null)
                foreach (StatModifier sm in pRace.statBases)
                {
                    if (sm == null) continue;
                    float v = sm.value;
                    if (sm.stat == StatDefOf.MoveSpeed) v = t.speed;
                    else if (sm.stat == StatDefOf.MarketValue) v = Mathf.Round(15f + t.size * 140f);
                    r.statBases.Add(new StatModifier { stat = sm.stat, value = v });
                }
            if (pRace.comps != null) r.comps = new List<CompProperties>(pRace.comps);
            if (pRace.modExtensions != null) r.modExtensions = new List<DefModExtension>(pRace.modExtensions);
            if (pRace.tools != null)
            {
                r.tools = new List<Tool>();
                for (int i = 0; i < pRace.tools.Count; i++)
                {
                    Tool tool = Copy(pRace.tools[i]);
                    if (tool == null) continue;
                    if (i == 0) tool.power = t.bite;
                    else tool.power = Mathf.Max(1f, t.bite * 0.6f);
                    if ((fish.defName == "Fish_Marlin" || fish.defName == "VCEF_RawSwordfish") && i == 1) { tool.label = "bill"; tool.power = 13f; tool.chanceFactor = 1f; }
                    if (fish.defName == "VCEF_RawLobster") tool.label = i == 0 ? "claw" : "pincer";
                    string own = PitCreatures.ToolLabel(fish.defName, i);
                    if (own != null) tool.label = own;
                    r.tools.Add(tool);
                }
            }
            RaceProperties rp = Copy(pRace.race);
            rp.baseBodySize = t.size;
            rp.baseHealthScale = Mathf.Clamp(t.size * 1.15f, 0.12f, 2.4f);
            if (PitLeviathan.Is(fish.defName)) rp.baseHealthScale = PitLeviathan.HealthOf(fish.defName);      // THE CESSPIT'S LEVIATHANS (PitLeviathans.cs)
            rp.baseHungerRate = Mathf.Clamp(t.size * 0.3f, 0.05f, 0.6f);
            rp.predator = t.predator;
            if (t.predator) { rp.foodType = FoodTypeFlags.CarnivoreAnimal; rp.maxPreyBodySize = t.size * 0.9f; }
            rp.manhunterOnDamageChance = t.temper;
            rp.manhunterOnTameFailChance = t.temper * 0.3f;
            rp.herdAnimal = t.gMax > 2;
            r.race = rp;
            DefGenerator.AddImpliedDef<ThingDef>(r, false);

            // ---- the kind
            PawnKindDef k = Copy(pKind);
            k.defName = kindName;
            k.label = label;
            k.generated = true;
            k.shortHash = 0;
            k.ClearCachedData();
            k.race = r;
            k.combatPower = Mathf.Round(8f + t.size * 45f + (t.predator ? 25f : 0f) + t.temper * 20f);
            k.wildGroupSize = new IntRange(t.gMin, t.gMax);
            k.ecoSystemWeight = 0f;
            k.lifeStages = new List<PawnKindLifeStage>();
            PawnKindLifeStage ls = Copy(pKind.lifeStages[0]);
            ls.label = label;
            ls.labelPlural = label;
            var g = new GraphicData();
            g.texPath = TexFolder + fish.defName;
            g.graphicClass = info.known ? typeof(Graphic_Multi) : typeof(Graphic_FishAnimal);
            float shown = info.known ? FishFill.DrawSize(fish.defName, t.draw) : t.draw;      // the picture's empty canvas allowed for (FishFill)
            g.drawSize = new Vector2(shown, shown);
            g.shaderType = ShaderTypeDefOf.Cutout;
            ls.bodyGraphicData = g;
            if (pKind.lifeStages[0].dessicatedBodyGraphicData != null)
            {
                var dg = new GraphicData();
                dg.CopyFrom(pKind.lifeStages[0].dessicatedBodyGraphicData);
                float ds = Mathf.Clamp(t.draw * 0.75f, 0.45f, 1.6f);
                dg.drawSize = new Vector2(ds, ds);
                ls.dessicatedBodyGraphicData = dg;
            }
            k.lifeStages.Add(ls);
            k.modExtensions = pKind.modExtensions == null ? null : new List<DefModExtension>(pKind.modExtensions);
            // Ocean Floor brings sea life onto its sea floors from this note on a kind; the cesspit's own fish never get it
            if (oceanFloor != null && CesspitFish.IsPitFish(fish) && k.modExtensions != null) k.modExtensions.RemoveAll(delegate(DefModExtension e) { return e != null && oceanFloor.IsInstanceOfType(e); });
            if (oceanFloor != null && !CesspitFish.IsPitFish(fish))
            {
                try
                {
                    DefModExtension ext = Activator.CreateInstance(oceanFloor) as DefModExtension;
                    if (ext != null)
                    {
                        FieldInfo w = AccessTools.Field(oceanFloor, "weight");
                        if (w != null && w.FieldType == typeof(float)) w.SetValue(ext, Mathf.Clamp(0.22f - t.size * 0.08f, 0.05f, 0.2f));
                        if (k.modExtensions == null) k.modExtensions = new List<DefModExtension>();
                        k.modExtensions.Add(ext);
                    }
                }
                catch (Exception e) { Log.Warning("[Open Seas] fish animals: no Ocean Floor note for " + label + ": " + e.Message); }
            }
            DefGenerator.AddImpliedDef<PawnKindDef>(k, false);

            info.race = r; info.kind = k;
            return info;
        }

        // ---- which fish swim on this map: is there any fish animal whose fish these waters list?
        static readonly Dictionary<BiomeDef, bool> localAny = new Dictionary<BiomeDef, bool>();

        public static bool AnyLocal(Map map)
        {
            if (map == null || map.Biome == null) return false;
            bool any;
            if (localAny.TryGetValue(map.Biome, out any)) return any;
            any = false;
            for (int i = 0; i < all.Count && !any; i++) if (FishTiers.SwimsHere(all[i].fish, map)) any = true;
            localAny[map.Biome] = any;
            return any;
        }

        // ---- the picture of a fish that was not drawn by hand
        static readonly Dictionary<string, Texture2D[]> painted = new Dictionary<string, Texture2D[]>();

        // east, south, north. Main thread only.
        public static Texture2D[] Textures(string path)
        {
            Texture2D[] t;
            if (painted.TryGetValue(path, out t)) return t;
            FishInfo info = OfPath(path);
            FishSpec spec = null;
            string name = info == null ? path : info.fish.defName;
            try
            {
                spec = FishArt.Known(name);
                if (spec == null)
                {
                    float[] mid = null, dark = null, light = null;
                    if (info != null) Palette(info.fish, out mid, out dark, out light);
                    spec = FishArt.Guess(name, info == null ? null : info.fish.label, mid, dark, light);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a fish's shape: " + e, 81223701); }
            if (spec == null) spec = new FishSpec();
            int size = Mathf.Clamp(Mathf.RoundToInt((info == null ? 1f : info.draw) * 80f / 16f) * 16, 96, 224);
            t = new Texture2D[3];
            for (int v = 0; v < 3; v++)
            {
                FishSprite sp = FishArt.Render(spec, v, size);
                var px = new Color32[sp.W * sp.H];
                for (int i = 0; i < px.Length; i++) px[i] = new Color32(sp.Px[i * 4], sp.Px[i * 4 + 1], sp.Px[i * 4 + 2], sp.Px[i * 4 + 3]);
                var tex = new Texture2D(sp.W, sp.H, TextureFormat.RGBA32, true);
                tex.SetPixels32(px);
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.filterMode = FilterMode.Trilinear;
                tex.name = "OS_FishAnimal_" + name + (v == 0 ? "_east" : v == 1 ? "_south" : "_north");
                tex.Apply(true, false);
                t[v] = tex;
            }
            painted[path] = t;
            return t;
        }

        // The colours of a fish's item: its middle colour, a dark one and a light one.
        static void Palette(ThingDef fish, out float[] mid, out float[] dark, out float[] light)
        {
            mid = dark = light = null;
            try
            {
                Texture2D src = fish.graphic == null || fish.graphic.MatSingle == null ? null : fish.graphic.MatSingle.mainTexture as Texture2D;
                if (src == null) return;
                int w = Mathf.Min(64, src.width), h = Mathf.Min(64, src.height);
                RenderTexture rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
                RenderTexture was = RenderTexture.active;
                Color32[] px;
                try
                {
                    Graphics.Blit(src, rt);
                    RenderTexture.active = rt;
                    var copy = new Texture2D(w, h, TextureFormat.RGBA32, false);
                    copy.ReadPixels(new Rect(0f, 0f, w, h), 0, 0);
                    px = copy.GetPixels32();
                    UnityEngine.Object.Destroy(copy);
                }
                finally { RenderTexture.active = was; RenderTexture.ReleaseTemporary(rt); }
                var lums = new List<float>();
                var cols = new List<Color32>();
                for (int i = 0; i < px.Length; i++)
                {
                    Color32 c = px[i];
                    float l = (c.r * 0.3f + c.g * 0.59f + c.b * 0.11f) / 255f;
                    if (c.a < 200 || l < 0.16f) continue;       // not the outline
                    cols.Add(c); lums.Add(l);
                }
                if (cols.Count < 12) return;
                var order = new List<int>();
                for (int i = 0; i < cols.Count; i++) order.Add(i);
                order.Sort(delegate(int a, int b) { return lums[a].CompareTo(lums[b]); });
                dark = Mean(cols, order, 0.05f, 0.3f);
                mid = Mean(cols, order, 0.35f, 0.65f);
                light = Mean(cols, order, 0.75f, 0.97f);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a fish's colours: " + e, 81223702); }
        }

        static float[] Mean(List<Color32> cols, List<int> order, float from, float to)
        {
            int a = Mathf.Clamp((int)(order.Count * from), 0, order.Count - 1), b = Mathf.Clamp((int)(order.Count * to), a + 1, order.Count);
            float r = 0f, g = 0f, bl = 0f;
            for (int i = a; i < b; i++) { Color32 c = cols[order[i]]; r += c.r; g += c.g; bl += c.b; }
            float n = (b - a) * 255f;
            return new[] { r / n, g / n, bl / n };
        }
    }

    // The picture of a fish animal that has no picture on disk: painted when it is first wanted (FishKinds.Textures).
    public class Graphic_FishAnimal : Graphic
    {
        Material east, south, north;

        public override void Init(GraphicRequest req)
        {
            data = req.graphicData;
            path = req.path;
            color = req.color;
            colorTwo = req.colorTwo;
            drawSize = req.drawSize;
            Shader shader = req.shader ?? ShaderDatabase.Cutout;
            try
            {
                // its own item's picture, the creature as its mod drew it (a guessed fish shape made crabs and
                // shrimp into tinted sardines); painted only if the item has none
                FishInfo info = FishKinds.OfPath(path);
                Texture2D icon = info == null || info.fish == null ? null : info.fish.uiIcon;
                if (icon != null && icon != BaseContent.BadTex)
                {
                    east = south = north = MaterialPool.MatFrom(new MaterialRequest(icon, shader, color));
                    return;
                }
                Texture2D[] t = FishKinds.Textures(path);
                east = MaterialPool.MatFrom(new MaterialRequest(t[0], shader, color));
                south = MaterialPool.MatFrom(new MaterialRequest(t[1], shader, color));
                north = MaterialPool.MatFrom(new MaterialRequest(t[2], shader, color));
            }
            catch (Exception e)
            {
                Log.ErrorOnce("[Open Seas] a fish's picture: " + e, 81223703);
                east = south = north = BaseContent.BadMat;
            }
        }

        public override Material MatSingle { get { return south; } }
        public override Material MatNorth { get { return north; } }
        public override Material MatSouth { get { return south; } }
        public override Material MatEast { get { return east; } }
        public override Material MatWest { get { return east; } }
        public override bool WestFlipped { get { return true; } }
        public override bool ShouldDrawRotated { get { return false; } }

        public override Graphic GetColoredVersion(Shader newShader, Color newColor, Color newColorTwo)
        {
            return GraphicDatabase.Get<Graphic_FishAnimal>(path, newShader, drawSize, newColor, newColorTwo, data);
        }
    }
}
