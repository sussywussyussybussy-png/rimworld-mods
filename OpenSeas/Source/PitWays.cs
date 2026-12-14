// WAYS (the creature redesign, Design/Redesign.md). Too many of the cesspit's creatures were the same animal in a new
// colour: every themed floor had a crab, a jelly, a snail, an eel, a cuttle, a hunting shark and a whale, built alike
// and behaving alike. In the redesign each of those becomes a different kind of animal, and most get one or two WAYS
// of their own: what their attack does, what they do when hurt, what they do when they die, and what they do while
// they are about. A way belongs to the kind of animal, not to its grade (the counterparts of Counterparts.cs are a
// grade's, and come on top).
//
//  WHAT ITS ATTACK DOES (on a hit in melee):
//   - Venom: toxic buildup.            - Grip: holds the victim a moment (a short stun).
//   - Leech: heals itself a little.    - Numb: the victim is a little numbed (anaesthetic, a little).
//   - Scald: a small burn.             - Chill: a little hypothermia.
//  WHEN IT IS HURT:
//   - Ink: a cloud in the attacker's face (a moment's stun) and it is gone (flees).
//   - Spines: whoever hit it in melee is stabbed.      - Shock: whoever hit it in melee is stunned, sparks.
//   - ShellUp: it shuts itself up and takes half from every blow for a while (ShellTicks).
//   - Shed: once, it leaves a piece of itself behind (one of its own fish) and gets away.
//   - Alarm: every one of its kind near it scatters.
//   - Dazzle: it flashes, and whoever hurt it, if near (DazzleRange), cannot see for a moment (a stun).
//  WHEN IT DIES:
//   - Brood: its young, carried on it, swim free (BroodCount of its kind, the small ones only).
//  WHILE IT IS ABOUT (every 250 ticks, from PitHunt):
//   - Zap: a diver right beside it is jolted, now and then.
//   - Shy: it keeps away from divers (flees one within ShyRange).
//   - Mend: it tends a hurt one of its kind near it.
//   - Curious: it comes up to the nearest diver and keeps beside them, harmless (until it is hurt).
//
// In the cesspit's layers and its crystal shallows (the surface's five fish, round 1120). ErrorOnce 81224373 to 81224377. Not tested in the
// game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitWays
    {
        public const int Venom = 1, Grip = 2, Leech = 4, Numb = 8, Scald = 16, Chill = 32;
        public const int Ink = 64, Spines = 128, Shock = 256, ShellUp = 512, Shed = 1024, Alarm = 2048;
        public const int Brood = 4096;
        public const int Zap = 8192, Shy = 16384, Mend = 32768, Curious = 65536;
        public const int Dazzle = 131072;

        public const float DazzleRange = 4f;
        public const int DazzleTicks = 70;
        public const int GripTicks = 40, InkTicks = 50, ShockTicks = 90, ZapTicks = 45, ShellTicks = 600;
        public const float ShyRange = 6f, CuriousRange = 10f, MendRange = 6f, AlarmRange = 16f;
        public const int BroodCount = 2, BroodCap = 8;     // no more young once there are this many of its kind about
        static readonly HashSet<int> born = new HashSet<int>();

        // Every redesigned creature's ways. Filled in round by round as the redesign goes (Design/Redesign.md).
        static readonly Dictionary<string, int> ways = new Dictionary<string, int>
        {
            // the crystal shallows, the cesspit's surface (round 1120)
            { "Fish_Pit_GlassMinnow", Shy | Alarm },         // a shoal turns away from a wader all at once, and scatters if one is hurt
            { "Fish_Pit_PrismPerch", Spines | Dazzle },      // every scale a prism, and every fin a spine
            { "Fish_Pit_Sunsucker", Ink },                   // a flatfish: it lifts off the bottom in a cloud of sand
            { "Fish_Pit_CrystalRibbon", Shy },               // a scarf dropped in the water slides away from a hand
            { "Fish_Pit_BubbleCarp", Alarm },                // it blows its bubble, and the others bolt (the bubble takes the first shot: PitBubble, round 1154)
            // the drowned launderette (redesign round 1)
            { "Fish_Pit_OddSockCrab", Shed | Shy },          // a sock-shaped sea cucumber: leaves its sock behind
            { "Fish_Pit_SudsJelly", Alarm | Brood },         // a ring of salps: scatters when hurt, its buds swim free
            { "Fish_Pit_LintFish", Curious | Spines },       // a fluffy sea mouse (a bristle worm) that follows you about, and prickles
            { "Fish_Pit_SpinSquid", Mend },                  // a spin dolphin: the others nurse a hurt one
            { "Fish_Pit_IroningRay", Scald | ShellUp },      // a flat hot slipper lobster
            { "Fish_Pit_TumbleShark", Grip | Numb },         // a sheet-white sea snake that wraps and rolls
            { "Fish_Pit_DryerSeal", Grip },                  // a cream bear that hugs and does not let go
            // the fallen stars (redesign round 2); the sea angel was already its own animal
            { "Fish_Pit_CometCrab", Spines },                // a comet-tailed sea urchin
            { "Fish_Pit_MeteorSnail", ShellUp },             // an iron-plated chiton
            { "Fish_Pit_NebulaEel", Grip | Venom },          // a ribbon worm with a sticky poisonous proboscis
            { "Fish_Pit_Constellation", Shed },              // a basket star that lets go an arm
            // the salt cathedral (redesign round 3); the saltfin was already its own fish
            { "Fish_Pit_HaliteCrab", Shy },                  // a salt-crusted horseshoe crab
            { "Fish_Pit_Saltfin", Alarm },                   // round 1180: the little congregation at a pillar scatters as one
            { "Fish_Pit_SeaAngel", Dazzle },                 // round 1180: its orange heart flares like a struck spark
            { "Fish_Pit_SaltSunfish", Ink },                 // a cow-sized sea hare
            { "Fish_Pit_PillarEel", Brood },                 // a seahorse father
            { "Fish_Pit_BrineShark", Spines },               // a salt-toothed sawfish, its skin rough as a salt block
            { "Fish_Pit_CenserJelly", Dazzle },              // a glowing pyrosome
            { "Fish_Pit_RoseRay", ShellUp },                 // a stained-glass sand dollar
            // the lost property office (redesign round 4); the nudibranch stings (PitStings), the walrus has its story
            { "Fish_Pit_Tagfish", Alarm },                   // a swarm of sand hoppers
            { "Fish_Pit_ClerkCrab", Shock },                 // a pistol shrimp: its snap stuns
            { "Fish_Pit_MothJelly", Shy },                   // sea butterflies
            { "Fish_Pit_NightPorter", Grip },                // a triggerfish that hangs on
            { "Fish_Pit_WatchSnail", ShellUp },              // a brass scallop that snaps shut
            // the drowned bathhouse (redesign round 5); the soapfish was already its own fish, the matron has her story
            { "Fish_Pit_LoofahCrab", Curious },              // a cushion star that comes and scrubs you
            { "Fish_Pit_TowelRay", Brood },                  // a flatworm: cut in two, both halves swim off
            { "Fish_Pit_SteamEel", Shy },                    // a lungfish that slips back into the pipes
            { "Fish_Pit_ScaldShark", Scald },                // a barracuda whose bite scalds
            { "Fish_Pit_PlugSnail", ShellUp },               // a sea squirt that clenches tight
            // the drowned clockworks (redesign 6)
            { "Fish_Pit_Cogfish", ShellUp },                 // a limpet clamps flat to the wheel
            { "Fish_Pit_TickCrab", Dazzle },                 // a sea firefly lets go all its light
            { "Fish_Pit_PendulumRay", Shed },                // a sea lily lets an arm go
            { "Fish_Pit_CuckooEel", Spines },                // a toadfish's hollow back spines
            { "Fish_Pit_RatchetShark", Numb },               // a mantis shrimp's blow
            { "Fish_Pit_HourglassSnail", Mend },             // a peanut worm's cut closes
            // the drowned observatory (redesign 7)
            { "Fish_Pit_Lensfish", Alarm },                  // a cloud of copepods scatters
            { "Fish_Pit_OrreryCrab", Shed },                 // a brittle star lets an arm go
            { "Fish_Pit_ChartRay", Grip },                   // a wobbegong does not let go
            { "Fish_Pit_CometEel", Shy },                    // a flying fish will not let a diver near
            { "Fish_Pit_EclipseShark", Chill },              // a bite as cold as the dark
            { "Fish_Pit_MoonSnail", ShellUp },               // an abalone clamps to the floor
            { "Fish_Pit_Astronomer", Curious },              // a narwhal looks over a diver's shoulder
            // the drowned nursery (redesign 8)
            { "Fish_Pit_CradleFry", Alarm },                 // a cloud of lancelets scatters
            { "Fish_Pit_RattleCrab", Ink },                  // a boxfish's bitter cloud
            { "Fish_Pit_MobileJelly", Brood },               // the barnacles' young drift off
            { "Fish_Pit_LullabyEel", Shy },                  // a pipefish slips away
            { "Fish_Pit_BogeyShark", Grip },                 // a frogfish's mouth does not let go
            { "Fish_Pit_NightlightSnail", ShellUp },         // an oyster shuts tight
            { "Fish_Pit_Nursemaid", Curious },               // a manatee minds a diver
            // the sea's post office (redesign 9)
            { "Fish_Pit_Stampfish", Shy },                   // a mudskipper skips away
            { "Fish_Pit_FrankingCrab", Alarm },              // the paddlefish scatter
            { "Fish_Pit_EnvelopeRay", Grip },                // a mussel shuts on a hand
            { "Fish_Pit_SealingWaxEel", Venom },             // a fireworm's burning bristles
            { "Fish_Pit_DeadLetterShark", Shock },           // an electric ray's shock
            { "Fish_Pit_InkwellSnail", ShellUp },            // a fanworm into its tube
            { "Fish_Pit_Postmaster", Curious },              // a pelican with something for a diver
            // the drowned fairground (redesign 10)
            { "Fish_Pit_CandyflossJelly", Shed },            // a tuft of soft coral comes away
            { "Fish_Pit_HooplaCrab", Curious },              // a penguin comes to see what a diver has got
            { "Fish_Pit_DodgemRay", Spines },                // a porcupinefish puffed up
            { "Fish_Pit_GhostTrainEel", Alarm },             // the olms turn and go
            { "Fish_Pit_BarkerShark", Grip },                // a cormorant's hooked beak holds
            { "Fish_Pit_MirrorCarp", Dazzle },               // a sea moth flashes like a mirror
            // the drowned railway station (redesign 11)
            { "Fish_Pit_PorterCrab", Curious },              // a jawfish comes up as if a diver had luggage
            { "Fish_Pit_SignalRay", Dazzle },                // a gurnard's fans flash open
            { "Fish_Pit_WhistleFish", Alarm },               // the razorfish scatter, whistling
            { "Fish_Pit_CoalEel", ShellUp },                 // a tardigrade pulls itself in
            { "Fish_Pit_GuardShark", Numb },                 // the flat of a swordfish's sword
            { "Fish_Pit_TailLampSnail", Venom },             // a glowworm's numbing, poisoning bite
            // the drowned lido (redesign 12)
            { "Fish_Pit_BathingCapJelly", Dazzle },          // a sea pansy lights up green when touched
            { "Fish_Pit_CostumeMullet", Alarm },             // the humbug shoal scatters
            { "Fish_Pit_DeckchairCrab", Shy },               // a plaice slides away, unhurried
            { "Fish_Pit_TurnstileEel", Grip },               // a caecilian winds round the ankle
            { "Fish_Pit_ChlorineRay", Curious },             // a cleaner goby comes up to be useful
            { "Fish_Pit_DrainShark", Leech },                // a snakehead feeds as it bites
            // the drowned department store (redesign 13)
            { "Fish_Pit_MannequinCrab", Alarm },             // the egrets all go at once
            { "Fish_Pit_HatboxSnail", ShellUp },             // a lamp shell shuts its lid
            { "Fish_Pit_PriceTagSquid", Dazzle },            // a butterflyfish's eye-spot flashes
            { "Fish_Pit_LiftAngler", Venom },                // a diving bell spider's bite
            { "Fish_Pit_FurCuttle", Curious },               // a sloth comes slowly to see what kind of coat you are
            { "Fish_Pit_FloorwalkerShark", Grip },           // what a crocodile seizes it holds
            // the drowned planetarium (redesign 14)
            { "Fish_Pit_UsherCrab", Curious },               // a pineconefish comes to show you to a seat
            { "Fish_Pit_DomeJelly", Shed },                  // a larvacean leaves its house behind
            { "Fish_Pit_OrreryFish", Alarm },                // the whirligigs' little system scatters
            { "Fish_Pit_ProjectorOctopus", Shock },          // a stargazer's battery behind the eyes
            { "Fish_Pit_MeteorEel", Numb },                  // an arrow worm's numbing bite
            { "Fish_Pit_BlackoutShark", Chill },             // a bite cold as the space between stars
            // the drowned ballroom (redesign 15)
            { "Fish_Pit_WaltzCrab", Mend },                  // a grebe comes back for its hurt partner
            { "Fish_Pit_ChandelierJelly", Dazzle },          // a cave glowworm flares
            { "Fish_Pit_SequinFish", Alarm },                // the sardine shoal scatters
            { "Fish_Pit_TangoSquid", Spines },               // a lionfish's venomous spines
            { "Fish_Pit_MaskCuttle", Shy },                  // an angelfish keeps to the edges
            { "Fish_Pit_CutInShark", Grip },                 // a frigatebird holds what it takes
            // the drowned school (redesign 16)
            { "Fish_Pit_ChalkCrab", Shed },                  // a foram leaves a chamber behind
            { "Fish_Pit_PencilFish", Alarm },                // the pencil fish scatter out of line
            { "Fish_Pit_HopscotchSnail", Shy },              // a frog hops off
            { "Fish_Pit_TruantSquid", Curious },             // the class clown comes to see if you're any fun
            { "Fish_Pit_PrefectCuttle", ShellUp },           // a caddis larva pulls into its case
            { "Fish_Pit_HeadmasterShark", Numb },            // a rap of the bill, like the knuckles
            // the drowned greenhouse (redesign 17)
            { "Fish_Pit_PottingCrab", Shy },                 // a gopher bolts down a hole
            { "Fish_Pit_GreenflyJelly", Brood },             // a water flea's young swim out of it
            { "Fish_Pit_LadybirdSnail", Ink },               // a ladybird bleeds bitter yellow from its knees
            { "Fish_Pit_HawkmothSquid", Alarm },             // one bat shrieks and they all go
            { "Fish_Pit_NightshadeCuttle", Venom },          // the loris's poison bite
            { "Fish_Pit_ThornShark", Grip },                 // the butcher bird does not let go
            // the drowned cinema (redesign 18)
            { "Fish_Pit_PopcornCrab", Brood },               // an earwig mother's brood scatters under the seats
            { "Fish_Pit_IcesJelly", ShellUp },               // a cone worm pulls into its cornet
            { "Fish_Pit_ReelSnail", Ink },                   // a millipede oozes something bitter
            { "Fish_Pit_NewsreelSquid", Curious },           // a parrot comes to see who is in
            { "Fish_Pit_UsheretteCuttle", Dazzle },          // the usherette's torch in your eyes
            { "Fish_Pit_LateShowShark", Chill },             // the worst part of the picture
            // the drowned toyshop (redesign 19)
            { "Fish_Pit_TinSoldierCrab", Scald },            // a soldier ant's acid sting
            { "Fish_Pit_MarbleJelly", Brood },               // a volvox's young roll out of it
            { "Fish_Pit_SpinningTopSnail", Shy },            // a phalarope spins off out of reach
            { "Fish_Pit_JackInTheBoxSquid", Alarm },         // a meerkat shrieks
            { "Fish_Pit_PuppetCuttle", Curious },            // a chameleon comes to look, one eye then the other
            { "Fish_Pit_NutcrackerShark", Grip },            // a hyena's jaw does not let go
            // the drowned bakery (redesign 20)
            { "Fish_Pit_CrustyCrab", Shy },                  // the sparrows are off into the rafters
            { "Fish_Pit_DoughJelly", Ink },                  // a camel spits
            { "Fish_Pit_BunSnail", Spines },                 // a hedgehog's spines
            { "Fish_Pit_YeastSquid", Curious },              // a piglet comes to see what you've got
            { "Fish_Pit_FlourCuttle", Dazzle },              // flour in your eyes
            { "Fish_Pit_RollingPinShark", Numb },            // flattened
            // the drowned photographer's studio (redesign 21)
            { "Fish_Pit_TripodCrab", Shy },                  // a giraffe lopes off, all neck and knees
            { "Fish_Pit_FlashbulbJelly", Dazzle },           // the flash
            { "Fish_Pit_SepiaSnail", Shed },                 // a moth leaves its scales in your hand
            { "Fish_Pit_NegativeSquid", Alarm },             // a zebra barks and they're all off
            { "Fish_Pit_DarkroomCuttle", Numb },             // a mole's numbing bite
            { "Fish_Pit_ShutterShark", Grip },               // an owl's talons do not let go
            // the drowned grand hotel (redesign 22)
            { "Fish_Pit_BellhopCrab", Mend },                // raccoons look after their own
            { "Fish_Pit_RoomServiceJelly", ShellUp },        // a pangolin curls up tight
            { "Fish_Pit_DoormanSnail", Alarm },              // a peacock screams
            { "Fish_Pit_SleepwalkerSquid", Curious },        // a sifaka comes to look at anyone awake
            { "Fish_Pit_ChambermaidCuttle", Shy },           // a magpie is off in a flutter
            { "Fish_Pit_DoNotDisturbShark", Numb },          // a cassowary's kick
            // the drowned roller rink (redesign 23)
            { "Fish_Pit_RollerCrab", Curious },              // a stoat comes to look at anybody new
            { "Fish_Pit_DiscoBallJelly", Dazzle },           // mirror scales flare
            { "Fish_Pit_OrganistSnail", Alarm },             // a lyrebird sings everything being frightened
            { "Fish_Pit_CouplesSkateSquid", Mend },          // sugar gliders groom each other
            { "Fish_Pit_SkateKeyCuttle", Shed },             // a cricket leaves you a leg
            { "Fish_Pit_SpeedSkateShark", Grip },            // a wolf does not let go
            // the drowned ice-cream parlour (redesign 24)
            { "Fish_Pit_SundaeCrab", Brood },                // the little ones scatter from under the chairs
            { "Fish_Pit_WaferJelly", Dazzle },               // a sea pen glows when touched
            { "Fish_Pit_SprinkleSnail", Shy },               // a starling is gone in a whirr
            { "Fish_Pit_BrainFreezeSquid", Chill },          // an arctic fox's bite is colder still
            { "Fish_Pit_ScoopCuttle", Alarm },               // a beaver slaps its tail
            { "Fish_Pit_KnickerbockerShark", Grip },         // a honey badger does not let go
            // the drowned barber's shop (redesign 25)
            { "Fish_Pit_LatherCrab", Shy },                  // a froghopper is gone in one leap
            { "Fish_Pit_PoleJelly", Alarm },                 // a red panda stands up tall and hisses
            { "Fish_Pit_WaxSnail", Venom },                  // a bumblebee stings
            { "Fish_Pit_StropSquid", Mend },                 // a colugo wraps its hurt ones in its skin
            { "Fish_Pit_QuiffCuttle", Ink },                 // a hoopoe smells dreadful
            { "Fish_Pit_CutThroatShark", Leech },            // a cut-throat bite bleeds and bleeds
            // the drowned chemist's shop (redesign 26)
            { "Fish_Pit_PillCrab", Brood },                  // its young come tumbling out
            { "Fish_Pit_CarboyJelly", Dazzle },              // a lacewing flashes green
            { "Fish_Pit_CoughDropSnail", Shy },              // a dormouse is gone into a drawer
            { "Fish_Pit_LeechSquid", Curious },              // a mongoose comes to look at anyone new
            { "Fish_Pit_PestleCuttle", Alarm },              // a kiwi shrieks
            { "Fish_Pit_PoisonShark", Venom },               // a komodo's bite is venomous
            // the drowned tailor's shop (redesign 27)
            { "Fish_Pit_PinCrab", Spines },                  // a tenrec is all pins
            { "Fish_Pit_TapeJelly", Dazzle },                // a bird-of-paradise flares its cape
            { "Fish_Pit_ThimbleSnail", Shed },               // a chinchilla leaves a handful of fur
            { "Fish_Pit_ShearsSquid", Mend },                // tailorbirds stitch each other's hurts
            { "Fish_Pit_ChalkCuttle", Venom },               // a platypus's spur
            { "Fish_Pit_NeedleShark", Numb },                // a hornet's sting numbs
            // the drowned park (redesign 28)
            { "Fish_Pit_CornetCrab", Alarm },                // the whole gaggle goes off
            { "Fish_Pit_SheetMusicJelly", Shy },             // a butterfly is off on the breeze
            { "Fish_Pit_BenchSnail", ShellUp },              // a wombat turns its hard rump
            { "Fish_Pit_BatonSquid", Curious },              // a mantis turns to watch
            { "Fish_Pit_CymbalCuttle", Shed },               // a cicada leaves its skin
            { "Fish_Pit_TubaShark", Grip },                  // a lion holds what it gets
            // the drowned telephone exchange (redesign 29)
            { "Fish_Pit_JackCrab", Alarm },                  // a woodpecker drums on the board
            { "Fish_Pit_CordJelly", Grip },                  // a velvet worm's cords hold
            { "Fish_Pit_BakeliteSnail", Shy },               // a jerboa is gone in three hops
            { "Fish_Pit_DialSquid", Curious },               // a kinkajou comes down to look
            { "Fish_Pit_LampCuttle", Dazzle },               // a nightjar's eyes flare
            { "Fish_Pit_PartyLineShark", Leech },            // a serval's claws open you up
            // the drowned printing works (redesign 30)
            { "Fish_Pit_TypeCrab", Brood },                  // a packrat leaves a litter
            { "Fish_Pit_InkJelly", Ink },                    // a skunk sprays you blind
            { "Fish_Pit_GalleySnail", ShellUp },             // a Surinam toad flattens itself to the floor
            { "Fish_Pit_PressSquid", Mend },                 // a gibbon mends quickly
            { "Fish_Pit_ProofCuttle", Shed },                // a leaf insect sheds a leg
            { "Fish_Pit_GuillotineShark", Grip },            // a falcon's talons do not let go
            // the drowned waxworks (redesign 31)
            { "Fish_Pit_WickCrab", Dazzle },                 // a candlefish's flame flares up
            { "Fish_Pit_DripJelly", Shy },                   // mealybugs creep away
            { "Fish_Pit_SealSnail", Curious },               // a hyrax comes to see who is there
            { "Fish_Pit_MouldSquid", Alarm },                // martins dive at you together
            { "Fish_Pit_LikenessCuttle", Venom },            // a shield bug stinks and burns
            { "Fish_Pit_CurtainShark", Leech },              // a devil's bite holds and drains
            // the drowned fire station (redesign 32)
            { "Fish_Pit_HydrantCrab", Spines },              // a barrel sponge is full of glassy needles
            { "Fish_Pit_HelmetJelly", Alarm },               // a hornbill's cackle
            { "Fish_Pit_BucketSnail", Curious },             // a quokka comes to see who is there
            { "Fish_Pit_HoseSquid", Venom },                 // a cobra's bite
            { "Fish_Pit_EmberCuttle", Scald },               // a binturong's glowing bite scalds
            { "Fish_Pit_AlarmShark", Grip },                 // a terror bird's beak does not let go
            // the drowned pawnshop (redesign 33)
            { "Fish_Pit_TicketCrab", Leech },                // a tick drinks
            { "Fish_Pit_LedgerSnail", Grip },                // an antlion's jaws stay shut
            { "Fish_Pit_ThreeBallJelly", Alarm },            // tamarins shriek the shop down
            { "Fish_Pit_GrilleEel", Shy },                   // a bongo is gone between the shelves
            { "Fish_Pit_TallowCuttle", Dazzle },             // a midshipman's lights all flash at once
            { "Fish_Pit_BrokerShark", Ink },                 // a skua spatters you
            // the drowned bowling alley (redesign 34)
            { "Fish_Pit_TenpinCrab", Alarm },                // a crane bugles the alley awake
            { "Fish_Pit_BallSnail", ShellUp },               // a dung beetle lies still as a stone
            { "Fish_Pit_ShoeJelly", Venom },                 // a shrew's bite
            { "Fish_Pit_GutterEel", Grip },                  // a coypu's orange teeth hold on
            { "Fish_Pit_ScoreCuttle", Curious },             // a numbat comes to see who is bowling
            { "Fish_Pit_StrikeShark", Spines },              // a buffalo's horns toss what touches it
            // the drowned cottage hospital (redesign 35)
            { "Fish_Pit_BedpanCrab", Shy },                  // a spoonbill flies off down the ward
            { "Fish_Pit_ThermometerSnail", Curious },        // a tarsier turns its head right round to look
            { "Fish_Pit_BandageJelly", Mend },               // a webspinner's tunnels mend overnight
            { "Fish_Pit_DripEel", Numb },                    // a mosquito's anaesthetic
            { "Fish_Pit_StarchCuttle", Alarm },              // a goat's bleat wakes the ward
            { "Fish_Pit_NightSisterShark", Leech },          // a fossa's bite drains
            // the drowned weather station (redesign 36)
            { "Fish_Pit_BarometerCrab", Alarm },             // a groundhog whistles the others up
            { "Fish_Pit_RainGaugeSnail", Shy },              // a water strider skates off at a touch
            { "Fish_Pit_WindsockJelly", Dazzle },            // a betta flares every fin at once
            { "Fish_Pit_IsobarEel", Grip },                  // an orb-weaver's silk holds
            { "Fish_Pit_CloudCuttle", Ink },                 // an alpaca spits a white cloud and is gone
            { "Fish_Pit_SquallShark", Chill },               // a harpy's strike comes in like a cold gust
            // the drowned town hall (redesign 37)
            { "Fish_Pit_StampCrab", Alarm },                 // a peccary clacks its tusks like a gavel
            { "Fish_Pit_BallotSnail", Mend },                // a wild dog pack licks its own well
            { "Fish_Pit_BuntingJelly", Dazzle },             // a bee-eater's blaze of carmine
            { "Fish_Pit_RibbonEel", Curious },               // a coati's nose is in everything
            { "Fish_Pit_MinuteCuttle", Spines },             // a secretary bird stamps on what strikes at it
            { "Fish_Pit_MayorShark", Leech },                // a mandrill's bite tears and drains
            // the drowned motor garage (redesign 38)
            { "Fish_Pit_SpannerCrab", Curious },             // a kea cannot leave anything alone
            { "Fish_Pit_SumpSnail", Alarm },                 // an oilbird screams the rest out
            { "Fish_Pit_InnerTubeJelly", Mend },             // a moose licks itself well
            { "Fish_Pit_DipstickEel", ShellUp },             // an echidna digs in and curls into its spines
            { "Fish_Pit_GoggleCuttle", Dazzle },             // a tree frog opens its red eyes all at once
            { "Fish_Pit_TowTruckShark", Grip },              // a leopard's bite holds
            // the drowned boatyard (redesign 39)
            { "Fish_Pit_CaulkingCrab", Brood },              // kill a termite and the mound pours out more
            { "Fish_Pit_TarSnail", Grip },                   // a stingless bee gums its attacker up with resin
            { "Fish_Pit_SailJelly", Dazzle },                // a sailfish lights up electric blue
            { "Fish_Pit_KeelEel", Shy },                     // a bittern slips away into the dark
            { "Fish_Pit_PlumbLineCuttle", ShellUp },         // a cuttle pulls its arms in tight (a bagworm until redraw 581)
            { "Fish_Pit_AdzeShark", Leech },                 // a wolverine's bite tears and drains
            // the drowned watermill (redesign 40)
            { "Fish_Pit_MillstoneCrab", Brood },             // there are always more harvest mice in the meal
            { "Fish_Pit_SackSnail", Shy },                   // an aardvark trundles off into the dark
            { "Fish_Pit_ChaffJelly", Ink },                  // a quelea flock bursts up in your face and is gone
            { "Fish_Pit_MillraceEel", Dazzle },              // a pronghorn flares its white rump
            { "Fish_Pit_HopperCuttle", Mend },               // a flying fox licks its hurts clean
            { "Fish_Pit_SluiceShark", Grip },                // a catfish holds what it gets
            // the drowned pottery (redesign 41)
            { "Fish_Pit_ClayCrab", Venom },                  // a potter wasp's sting
            { "Fish_Pit_GlazeSnail", Shed },                 // a silverfish slips out of its scales
            { "Fish_Pit_SlipJelly", Ink },                   // an archerfish spits slip in your face
            { "Fish_Pit_ThrowingEel", Shy },                 // a genet slips off into the dark
            { "Fish_Pit_SaggerCuttle", Alarm },              // a malleefowl's booming call
            { "Fish_Pit_KilnShark", Scald },                 // a kiln leopard's bite scalds
            // the drowned smithy (redesign 42)
            { "Fish_Pit_AnvilCrab", Alarm },                 // a bellbird clangs until the smithy rings
            { "Fish_Pit_BellowsJelly", Dazzle },             // a prairie chicken flashes its orange sacs
            { "Fish_Pit_HorseshoeSnail", Shed },             // a gecko drops its tail
            { "Fish_Pit_TongsEel", Grip },                   // a dobsonfly's tong jaws hold
            { "Fish_Pit_QuenchCuttle", Chill },              // a desman's bite is trough-cold
            { "Fish_Pit_FarrierShark", Venom },              // a rattlesnake's venom
            // the drowned brewery (redesign 43)
            { "Fish_Pit_CaskCrab", Dazzle },                 // a bowerbird flashes its lilac crest
            { "Fish_Pit_FrothJelly", Alarm },                // a cockatoo screams and the flock screams
            { "Fish_Pit_MaltSnail", Brood },                 // an aphid is born carrying the next ones
            { "Fish_Pit_BungEel", Curious },                 // a nuthatch noses round anything new
            { "Fish_Pit_CopperCuttle", Scald },              // a copper monkey's bite is hot as copper
            { "Fish_Pit_DraymanShark", Grip },               // a lammergeier's talons hold
            // the drowned dairy (redesign 44)
            { "Fish_Pit_ChurnCrab", Dazzle },                // a bustard turns itself inside out, a burst of white
            { "Fish_Pit_CreamJelly", Alarm },                // a skylark goes up singing a warning
            { "Fish_Pit_CurdSnail", Spines },                // a porcupine's quills
            { "Fish_Pit_WheyEel", Shy },                     // a tadpole keeps away
            { "Fish_Pit_ButterCuttle", Mend },               // squirrels tend each other
            { "Fish_Pit_MilkmaidShark", Leech },             // an assassin bug drains
            // the drowned ropewalk (redesign 45)
            { "Fish_Pit_HempCrab", Alarm },                  // a prairie dog barks and the town goes down
            { "Fish_Pit_TwineJelly", Shy },                  // an opossum keeps away
            { "Fish_Pit_OakumSnail", ShellUp },              // an ovenbird shuts itself in its oven
            { "Fish_Pit_HawserEel", Mend },                  // muskoxen tend each other
            { "Fish_Pit_KnotCuttle", Curious },              // a raven comes to look
            { "Fish_Pit_RopemakerShark", Grip },             // a python's coils hold
            // the drowned apiary (redesign 46)
            { "Fish_Pit_CombCrab", Curious },                // a hamerkop comes to look
            { "Fish_Pit_SmokeJelly", Ink },                  // a cloud of swifts bursts like smoke
            { "Fish_Pit_PropolisSnail", Shy },               // a honey possum keeps away
            { "Fish_Pit_DroneEel", Dazzle },                 // a hummingbird flashes its gorget
            { "Fish_Pit_SwarmCuttle", Alarm },               // a budgerigar shrieks and the flock goes up
            { "Fish_Pit_QueenShark", Venom },                // the hive comes after a honey buzzard, stinging
            // the drowned canal lock (redesign 47)
            { "Fish_Pit_WindlassCrab", Shy },                // a bilby keeps away
            { "Fish_Pit_SluiceJelly", Alarm },               // a dipper calls zit, zit
            { "Fish_Pit_PuddleSnail", Mend },                // flamingos dab each other's hurts
            { "Fish_Pit_LeggerEel", Dazzle },                // a stick insect flashes hidden red wings
            { "Fish_Pit_TillerCuttle", Curious },            // a monkeyfish comes to look
            { "Fish_Pit_PaddleShark", Grip },                // a shoebill's bill holds
            // the drowned pigeon loft (redesign 48)
            { "Fish_Pit_GritCrab", Curious },                // a hawfinch comes to look
            { "Fish_Pit_DownJelly", Mend },                  // eiders tend each other
            { "Fish_Pit_RingSnail", Ink },                   // a lemur waves a stink
            { "Fish_Pit_CooingEel", Alarm },                 // a loon wails and the loons wail back
            { "Fish_Pit_BasketCuttle", Shy },                // a pika keeps away
            { "Fish_Pit_PeregrineShark", Grip },             // a marten's teeth hold
            // redesign 49 (9 Dec): the first three mixed floors hold only the first of each kind (the snapper, the
            // grouper, the moon cuttlefish, the reef prowler, the kelp seal...), so none is remade; each gets ways of
            // its own instead. The reef prowler has none: hunting on sight is its way.
            // the drowned garden
            { "Fish_Pit_CoralEyeSnapper", Alarm },           // it sees you first, and the shoal goes
            { "Fish_Pit_WeedSprite", Shy },                  // the flock keeps to the weed
            { "Fish_Pit_VelvetRay", Ink },                   // a cloud of silt, and the cushion is gone
            { "Fish_Pit_SleepyGrouper", Grip },              // it wakes to swallow, and holds
            { "Fish_Pit_MoonCuttle", Dazzle },               // the bands ripple and the eye is lost in them
            { "Fish_Pit_FireflySquid", Curious },            // the blue lights come round the diver's lamp
            // the blazing reef
            { "Fish_Pit_CoralbackCrab", ShellUp },           // down under its own reef
            { "Fish_Pit_MimicOctopus", Ink },                // ink, and it is a flatfish somewhere else
            { "Fish_Pit_ClownTrigger", Spines },             // the trigger spine, locked up
            { "Fish_Pit_NightMoray", Grip },                 // a moray does not let go
            { "Fish_Pit_BobbitWorm", Venom },                // the jaws carry a venom that stills a fish
            // the kelp cathedral
            { "Fish_Pit_KelpSeal", Curious },                // comes to look at a diver, nose to mask
            { "Fish_Pit_Helicoprion", Grip },                // the whorl rolls a thing in
            { "Fish_Pit_Garibaldi", Alarm },                 // thumps at a diver on its patch, and the others go
            { "Fish_Pit_HairyFrogfish", Grip },              // layer one's new life: what it gets its mouth round stays there
            { "Fish_Pit_SunflowerStar", Shed },              // it leaves an arm and runs on the other twenty-three
            { "Fish_Pit_Lumpsucker", ShellUp },              // it clamps itself flat to the floor
            { "Fish_Pit_PistolShrimp", Shy },                // layer two's new life: back into its burrow under a glass root
            { "Fish_Pit_GiantIsopod", ShellUp },             // it rolls up into a ball of plates
            { "Fish_Pit_EmperorPenguin", Alarm },            // one is hurt and they are all gone, flying
            { "Fish_Pit_DumboOctopus", Shy },                // layer three's new life: it flaps off into the dark
            { "Fish_Pit_BlanketOctopus", Spines },           // the jelly threads she carries sting the hand that grabs her
            { "Fish_Pit_Placodus", Grip },                   // the cobble teeth shut and hold
            { "Fish_Pit_Narwhal", Alarm },                   // one is hurt and the pod is gone
            { "Fish_Pit_SarcasticFringehead", Grip },        // layer four's new life: it hangs on by the mouth
            { "Fish_Pit_MarineIguana", Shy },                // it slips off the rock into the water
            { "Fish_Pit_Hagfish", Ink },                     // a cloud of slime in place of ink
            { "Fish_Pit_TorpedoRay", Spines },               // the shock goes up the arm that grabs it
            { "Fish_Pit_Daggertooth", Grip },                // layer five's new life: the dagger goes in and holds
            { "Fish_Pit_Atolla", Dazzle },                   // its alarm goes off in the face of whatever hurt it
            { "Fish_Pit_Coffinfish", Shy },                  // it walks off along the shore
            { "Fish_Pit_Pyrosome", Shed },                   // a piece breaks off, and is a colony of its own
            { "Fish_Pit_BlackDrum", Alarm },                 // layer six's new life: it drums, and the others are gone
            { "Fish_Pit_Wreckfish", Grip },                  // the great jaw shuts and holds
            { "Fish_Pit_Cockeye", Ink | Dazzle },            // every light at once, then the ink
            { "Fish_Pit_PeaCrab", ShellUp },                 // back into its clam
            { "Fish_Pit_Moony", Shy | Alarm },               // layer seven's new life: a shoal of mirrors that turns away all at once
            { "Fish_Pit_CleanerWrasse", Curious },           // it comes to see if a diver needs cleaning
            { "Fish_Pit_TullyMonster", Shy },                // it has kept out of sight for three hundred million years
            { "Fish_Pit_Stargazer", Zap },                   // the electric organ behind its eyes
            { "Fish_Pit_TorchUsher", Shy | Dazzle },         // the stratum's new life: it turns its torches full on and is gone
            { "Fish_Pit_Weatherfish", Shy },                 // into the meal
            { "Fish_Pit_Ponyfish", Alarm },                  // the flash that warns the others
            { "Fish_Pit_GlassCatfish", Shy | Alarm },        // the whole shoal turns at once
            { "Fish_Pit_BarberShrimp", Shy },                // the stratum's new life, II: back under the chair
            { "Fish_Pit_SeaSquirt", Ink },                   // squirts: it shoots its water out at whatever grabs it
            { "Fish_Pit_PaperNautilus", Shy | Ink },         // an octopus, ink and all
            { "Fish_Pit_Drumfish", Alarm },                  // the drumming goes fast, and the others hear it
            { "Fish_Pit_RinkSkate", Shy },                   // the stratum's new life, III: away round the curve
            { "Fish_Pit_ProvingPuffer", Spines },            // it rises all at once, crust and spines
            { "Fish_Pit_EscapementCrab", ShellUp },          // it stops, mid-tick, and shuts
            { "Fish_Pit_ValveClam", ShellUp },               // it shuts, and the beat goes on without it
            { "Fish_Pit_ShantyMidshipman", Alarm },          // the stratum's new life, IV: the hum goes up to a grunt, and they all hear it
            { "Fish_Pit_RoseShrimp", Shy },                  // the cloud of them comes apart and drifts off
            { "Fish_Pit_WheelOctopus", Shy | Ink },          // an octopus: a cloud of grey slip, and gone
            { "Fish_Pit_ShagreenDogfish", Curious },         // a catshark comes nosing at what is new
            { "Fish_Pit_SpiceDragonet", Shy | Venom },       // the stratum's new life, V: a dragonet, slimed and bitter, slips off under a stove
            { "Fish_Pit_VigilPinecone", ShellUp },           // it tucks into its armour and its lights go out
            { "Fish_Pit_SemaphoreCuttle", Shy | Ink },       // a cuttle: the signal drops, a cloud of ink, and gone
            { "Fish_Pit_LengthsMackerel", Alarm },           // the shoal turns all at once, a flash of silver, and the rest know
            { "Fish_Pit_BellSpider", Shy },                  // the stratum's new life, VI: back into its bubble, and the bubble up into the bell
            { "Fish_Pit_OrchardArcher", Alarm },             // a shoal: one spits a warning and they all scatter
            { "Fish_Pit_WardLeech", Shy },                   // it lets go and curls up small under a bed
            { "Fish_Pit_HoneyguideGoby", Shy | Alarm },      // it chatters the alarm and darts into a broken hive
            { "Fish_Pit_DoctorFish", Shy },                  // the stratum's new life, VII: the whole shoal down a drain grating at once
            { "Fish_Pit_CellarOlm", Shy },                   // back into the dark between two casks
            { "Fish_Pit_CourtingSeahorse", Shy },            // the pair grip a chair leg with their tails and go brown
            { "Fish_Pit_NeonGoby", Shy | Alarm },            // into the drum of a machine, blue stripe and all
            { "Fish_Pit_CanalCrayfish", Shy },               // the stratum's new life, VIII: backwards into its chink, claws up
            { "Fish_Pit_Milkfish", Shy | Alarm },            // a flash of silver and the whole dairy knows
            { "Fish_Pit_OperatorOctopus", Shy | Ink },       // a puff of ink over the board and it is under the stool
            { "Fish_Pit_DivingBeetle", Shy },                // down into the inspection pit on its bubble
            { "Fish_Pit_BottleOctopus", Shy | Ink },         // the stratum's new life, IX: a puff of ink and it is all the way down its bottle
            { "Fish_Pit_StarryFlounder", Shy },              // it flips sand over itself and the stars go out
            { "Fish_Pit_LeafSlug", Shy },                    // it folds its wings over its back and is a leaf
            { "Fish_Pit_PumpCucumber", Shy },                // it squirts itself backwards out of reach
            { "Fish_Pit_CushionStar", Shy },                 // the stratum's new life, X: it goes flat and hard as a hassock
            { "Fish_Pit_SeaPen", Shy },                      // it pulls itself down into the floor, quill and all
            { "Fish_Pit_Ropefish", Shy },                    // into the coils, and there is no telling it from the rope
            { "Fish_Pit_DecoratorCrab", Shy },               // it sits tight and is a heap of pawned things
            { "Fish_Pit_Archerfish", Shy },                  // the stratum's new life, XI: a spit in the eye, and gone
            { "Fish_Pit_HarlequinShrimp", Shy },             // into the wings
            { "Fish_Pit_BalloonPuffer", Shy },               // it blows up round and spiny and nothing will bite it
            { "Fish_Pit_CandyCrab", Shy },                   // back under the glass among the tubs
            { "Fish_Pit_StargazerSquid", Shy },              // the stratum's new life, XII: all its lights out at once
            { "Fish_Pit_BroodSeahorse", Shy },               // tail round a cradle rail, holding on
            { "Fish_Pit_RulerFish", Shy },                   // straight as a ruler down the corridor
            { "Fish_Pit_FlyingGurnard", Shy },               // wings flashed blue, and away along the floor
            { "Fish_Pit_Pinfish", Shy },                     // the stratum's new life, XIII: scattered like pins
            { "Fish_Pit_ThimbleHermit", Shy },               // all of it back inside the thimble
            { "Fish_Pit_PerformingWalrus", Shy },            // back into its cage, and the door pulled to
            { "Fish_Pit_WindowLobster", Shy },
            { "Fish_Pit_LensSnail", Shy },                   // the stratum's new life, XIV: drawn in under the lens
            { "Fish_Pit_Weathercock", Shy },                 // up the spindle and round to face away
            { "Fish_Pit_ModellerOctopus", Shy },             // in among the wax heads, one more face
            { "Fish_Pit_PincushionUrchin", Shy },            // sits tight on the cutting table, all pins
            { "Fish_Pit_ClockworkTurtle", Shy },             // the stratum's new life, XV: pulls in its tin head and runs down
            { "Fish_Pit_PortraitPuffer", Shy },              // puffs up harder
            { "Fish_Pit_Bonnethead", Shy },                  // off under the benches
            { "Fish_Pit_WishKoi", Shy },                     // down among the coins
            { "Fish_Pit_Velella", Shy },                     // the stratum's new life, XVI: blown off, sail and all
            { "Fish_Pit_MurmurSprat", Shy },                 // into the ball of the shoal
            { "Fish_Pit_Clingfish", Shy },                   // stuck flat under a holdfast
            { "Fish_Pit_EiderDuck", Shy },                   // back to the nests
            { "Fish_Pit_WeddellSeal", Shy },                 // the stratum's new life, XVII: up its breathing hole
            { "Fish_Pit_EagleRay", Shy },                    // off over the sand in two wingbeats
            { "Fish_Pit_OrangeRoughy", Shy },                // slowly, into the dark below the shelf
            { "Fish_Pit_SpongeCrab", Shy },                  // sits down under its sponge
            { "Fish_Pit_BobtailSquid", Shy },                // the stratum's new life, XVIII: into the sand, light and all
            { "Fish_Pit_BasketStar", Shy },                  // curls up into a fist
            { "Fish_Pit_Hammerhead", Curious },              // swings round to look, an eye at each end
            { "Fish_Pit_WreckLobster", Shy },                // backs into its hole in the hull, claws up
            { "Fish_Pit_PolarCod", Shy },                    // the stratum's new life, XIX: back into the cracks
            { "Fish_Pit_BoneFlower", Shy },                  // the plumes drawn down into the bone
            { "Fish_Pit_PetroleumFly", Shy },                // off over the tar
            { "Fish_Pit_GiantTubeworm", Shy },               // the plumes drawn back into the tubes
            { "Fish_Pit_SeaButterfly", Shy },                // the stratum's new life, XX: wings folded, it sinks
            { "Fish_Pit_QueueLobster", Shy },                // the queue goes round, in good order
            { "Fish_Pit_SalpChain", Shy },                   // the chain drifts on, pulsing
            { "Fish_Pit_HorseshoeCrab", Shy },               // down into the sand, tail and all
            { "Fish_Pit_SandDollar", Shy },                  // the stratum's new life, XXI: lies down flat, under the sand
            { "Fish_Pit_Cutlassfish", Curious },             // turns its blade of a body to look, head up
            { "Fish_Pit_Bristlemouth", Shy },                // the shoal goes off, all of it
            { "Fish_Pit_FrilledShark", Curious },            // comes slowly round, mouth open
            { "Fish_Pit_VentShrimp", Shy },                  // the swarm parts round a diver and closes again
            { "Fish_Pit_BigfinSquid", Shy },                 // it hangs at the edge of the lamp, and is gone
            { "Fish_Pit_GiantAmphipod", Curious },           // it comes to anything that stops moving
            { "Fish_Pit_SuckerOctopus", Shy },               // it closes its hand of lights and drifts off
            { "Fish_Pit_WhaleLouse", Curious },              // it hooks on to a diver's suit, as it would a whale
            { "Fish_Pit_FlyingFish", Shy },                  // the shoal takes off and glides away
            { "Fish_Pit_HeartUrchin", Shy },                 // it burrows back into the red floor
            { "Fish_Pit_Stonefish", Shy },                   // it shuffles off on its fins, slow, like stone moving
            { "Fish_Pit_SeaToad", Shy },                     // it blows itself up and waddles off on its hand-fins
            { "Fish_Pit_SeaSapphire", Shy },                 // it turns edge on, and is not there
            { "Fish_Pit_SeaFirefly", Shy },                  // the cloud puffs out blue and is somewhere else
            { "Fish_Pit_Flounder", Shy },                    // it lifts off the sand in a ripple and settles again further off
            { "Fish_Pit_Midshipman", Shy },                  // it stops humming and backs in under its bell
            { "Fish_Pit_SeaMouse", Shy },                    // it hunches up and lies still, a mitten again
            { "Fish_Pit_FlashlightFish", Curious },          // it follows a diver with its light
            { "Fish_Pit_Wentletrap", Shy },                  // it draws into its shell and is a turned part
            { "Fish_Pit_PelicanEel", Curious },              // it comes gaping out at a lamp, and keeps coming
            { "Fish_Pit_TelescopeOctopus", Shy },            // it turns its eyes up from the page and drifts off the shelf
            { "Fish_Pit_CockatooSquid", Shy },               // it pulls its head down into its mantle and is a glass ball
            { "Fish_Pit_Bloodbelly", Shy },                  // it beats its combs and drifts off among the eggs
            { "Fish_Pit_Lanternshark", Shy },                // it puts its lights out and is gone round the next turn of the stairs
            { "Fish_Pit_Needlefish", Shy },                  // it skims off across the pool in a line of little leaps
            { "Fish_Pit_WatchmanGoby", Curious },            // it goes ahead of a diver along the row, an usherette
            { "Fish_Pit_Cowfish", Shy },                     // it paddles off behind the toys, slowly, a toy wound down
            { "Fish_Pit_Butterfish", Shy },                  // it slips away along the cold stoves, flat to the iron
            { "Fish_Pit_Cardinalfish", Shy },                // the row breaks and closes again further off, still facing the light
            { "Fish_Pit_Goldfish", Curious },                // it comes over to see whether a diver has a coin
            { "Fish_Pit_Axolotl", Shy },                     // it walks off on its little hands, unhurried, smiling
            { "Fish_Pit_Opah", Shy },                        // it turns its edge to a diver and is gone, a new moon
            { "Fish_Pit_CarrierShell", Shy },                // it pulls in under its parcel and waits to be delivered
            { "Fish_Pit_Lionfish", Curious },                // it drifts up to the glass, spines fanned, to be looked at
            { "Fish_Pit_Pipefish", Shy },                    // the pair turn away across the floor, still in step
            { "Fish_Pit_BubbleEye", Curious },               // it bumps along towards a diver, looking at the ceiling
            { "Fish_Pit_PyjamaShark", Shy },                 // it curls up tighter and puts its tail over its eyes
            { "Fish_Pit_Seamoth", Shy },                     // it folds its wings and walks off on its fins
            { "Fish_Pit_BiscuitStar", Shy },                 // it creeps on, very slowly, into the dark of an oven
            { "Fish_Pit_Croaker", Curious },                 // it comes croaking up to whoever is on the line
            { "Fish_Pit_ConeSnail", Shy },                   // it draws in its harpoon and slides off under the counter
            { "Fish_Pit_SeaHare", Shy },                     // it lets out its ink and is gone in the cloud
            { "Fish_Pit_Firefish", Shy },                    // it drops down the nearest hole, spine first
            { "Fish_Pit_SleeperSkate", Shy },                // it lifts off the rails and slides away down the line
            { "Fish_Pit_VioletSnail", Shy },                 // it lets go its dye and drifts off under its raft
            { "Fish_Pit_Schoolmaster", Curious },            // it comes to see who is out of their seat
            { "Fish_Pit_SeaGooseberry", Shy },               // it draws in its threads and sinks away among the vines
            { "Fish_Pit_SodaShrimp", Shy },                  // it fizzes off up the soda fountain's spout
            { "Fish_Pit_Blobfish", Shy },                    // it slumps off between the figures, slowly
            { "Fish_Pit_MagpieWrasse", Curious },            // it comes to see if you have anything bright
            { "Fish_Pit_NurseShark", Curious },              // it comes to see who is not in their bed
            { "Fish_Pit_Bannerfish", Curious },              // it comes to lead you in procession
            { "Fish_Pit_PotterAngel", Shy },                 // it goes into a jug and does not come out
            { "Fish_Pit_Blacksmith", Curious },              // it comes to see what wants mending
            { "Fish_Pit_Barrelfish", Shy },                  // it backs into its barrel
            { "Fish_Pit_BargeHorse", Curious },              // it comes to be led
            { "Fish_Pit_Tumbler", Shy },                     // up and over and away
            { "Fish_Pit_Pupilfish", Curious },               // it comes to look at you
            { "Fish_Pit_FortuneJelly", Curious },            // it comes to tell your fortune
            { "Fish_Pit_FeejeeMermaid", Curious },           // it comes to be looked at, as it was made to be
            { "Fish_Pit_SafelightShrimp", Shy },             // it goes dark and is gone
            { "Fish_Pit_TurndownRay", Curious },             // it comes to turn down your bed
            { "Fish_Pit_RailPipefish", Shy },                // it holds on to the rail
            { "Fish_Pit_UpfallJelly", Shy },                 // it falls away upward
            { "Fish_Pit_Razorfish", Curious },               // it comes to give you a shave
            { "Fish_Pit_DarningEel", Curious },              // it comes to mend what is worn
            { "Fish_Pit_NocturneCarp", Curious },            // it comes to play you something slow
            { "Fish_Pit_PinsetterCrab", Shy },               // back into the dark behind the pins
            { "Fish_Pit_ForecastFlounder", Curious },        // it comes to be read
            { "Fish_Pit_OilCanPuffer", Spines | Venom },     // a puffer: it blows up into a ball of tin spines, and its flesh is poison
            { "Fish_Pit_CaulkingEel", Shy },                 // into the seam it came out of
            { "Fish_Pit_MillstoneRay", Curious },            // it comes to grind you something
            { "Fish_Pit_CreamSkimmer", Shy },                // back behind the milk pans
            { "Fish_Pit_SplicingEel", Curious },             // it comes to walk the ropewalk with you
            { "Fish_Pit_SmokerFish", Shy },                  // a puff of smoke and it is gone
            { "Fish_Pit_TopiaryPuffer", Spines | Venom },    // a puffer: it blows up rounder still, and its flesh is poison
            { "Fish_Pit_ContrailSwift", Curious },           // it comes screaming round to look at you
            { "Fish_Pit_UdderJelly", Shy },                  // it drifts back up to the shelf
            { "Fish_Pit_CatchlightMinnow", Shy },             // the glint is gone, and then it is somewhere else
            { "Fish_Pit_NurseGoby", Curious },                // it comes out to see if you need cleaning
            { "Fish_Pit_DresserCrab", Shy },                   // it backs into the kelp and is a clump of kelp
            { "Fish_Pit_ClearbloodFish", Shy },                // it goes white against the ice and is gone
            { "Fish_Pit_GlasswingButterfly", Shy },            // the clear fins vanish against the spires
            { "Fish_Pit_MudlarkCrab", Curious },               // it brings you what it found
            { "Fish_Pit_CarrionAmphipod", Shy },              // a swarm keeps to the dead
            { "Fish_Pit_SalmonShark", Curious },               // it comes up against a cold diver
            { "Fish_Pit_Spookfish", Shy },                     // it watches from the dark
            { "Fish_Pit_VenusGirdle", Shy },                   // it ripples off, rainbows and all
            { "Fish_Pit_SeaLily", Shy },                       // it folds its arms and creeps off on them
            { "Fish_Pit_BeardedSeal", Curious },               // it comes to sing at you
            { "Fish_Pit_VentMussel", Shy },                     // it shuts
            { "Fish_Pit_Ratfish", Spines | Venom },             // the spine on its back
            { "Fish_Pit_TripodFish", Shy },                     // it lifts off its legs and drifts away
            { "Fish_Pit_SabretoothFish", Curious },             // it comes to see if you will fit
            { "Fish_Pit_Wolffish", Grip },                      // it does not let go
            { "Fish_Pit_Whipnose", Curious },                   // it comes to drag its light past you
            { "Fish_Pit_Tubeshoulder", Dazzle | Shy },          // a cloud of blue light, and it is gone
            { "Fish_Pit_CuskEel", Shy },                        // head first into the mud
            { "Fish_Pit_Eurypterid", Grip | Spines },           // the grasping legs, and the tail spike
            { "Fish_Pit_SulphurEel", Curious | Scald },         // it comes to be stroked, and it is hot
            { "Fish_Pit_SilverDollar", Curious | Dazzle },      // it comes to look at itself, and flashes
            { "Fish_Pit_Nudibranch", Venom },                   // the sponges' poison in its skin
            { "Fish_Pit_Abalone", ShellUp },                    // it clamps down
            { "Fish_Pit_ChoirPipefish", Curious },              // it comes to hum beside you
            { "Fish_Pit_Pelagothuria", Shy },                   // it opens its veil and drifts down the nearest hole
            { "Fish_Pit_Argonaut", Shy | Dazzle },              // a puff of ink, and the paper shell bobs off
            { "Fish_Pit_PrismGoby", Curious | Dazzle },         // it comes to sit on your faceplate, and splits the light
            { "Fish_Pit_ScalyfootSnail", ShellUp | Scald },     // it pulls into its iron, and the iron is hot
            { "Fish_Pit_SeepMussel", ShellUp },                 // it clamps down
            { "Fish_Pit_Osedax", Shy },                         // the plume pulls back into the bone
            { "Fish_Pit_SinusRay", Shy },                       // it gives you a spark and flaps off
            { "Fish_Pit_FriezeWrasse", Curious },               // it swims up to see if you need cleaning
            { "Fish_Pit_CatalogueBlenny", Shy },                // it backs into its drawer
            { "Fish_Pit_GlassComb", Shy },                      // it drifts off, running with rainbows
            { "Fish_Pit_BellDrum", Shy },                       // it booms and goes back under its bell
            { "Fish_Pit_CandlingGoby", Curious },               // it brings its egg to show you
            { "Fish_Pit_Halfbeak", Shy | Alarm },               // it skips away, and the school with it
            { "Fish_Pit_LatticeFlounder", Shy },                // it slides off the tray
            { "Fish_Pit_SaltPuffer", Spines | ShellUp },        // it puffs up, crusted hard and prickly with salt
            { "Fish_Pit_TributeDory", Curious },                // it comes to spin you a coin
            { "Fish_Pit_NestGourami", Shy },                    // it hides under its raft
            { "Fish_Pit_FinderGurnard", Curious },              // it walks over to see what you have dropped
            { "Fish_Pit_SteamBlenny", Shy },                    // it backs into its pipe
            { "Fish_Pit_MatineeIdol", Curious },                // it comes to the footlights for its audience
            { "Fish_Pit_MetronomeSquirrelfish", Shy },          // it keeps to the shadow of the wheels
            { "Fish_Pit_StarPuffer", Shy },                     // it puffs and backs off
            { "Fish_Pit_NurseDiscus", Shy },                    // it takes its fry away
            { "Fish_Pit_FrankedRemora", Curious },              // it comes to deliver
            { "Fish_Pit_StrongmanGrouper", Curious },           // it wants an audience for the striker
            { "Fish_Pit_ZebraShark", Shy },                     // it lies still and lets you come to it
            { "Fish_Pit_SignalmanJack", Shy },                  // it keeps to its timetable, not to you
            { "Fish_Pit_LampOilBlenny", Shy },                  // it slips back into the tank
            { "Fish_Pit_DivingFlyingfish", Curious },           // it wants an audience for the dive
            { "Fish_Pit_HaberdasherSole", Shy },                // it lies flat on the counter
            { "Fish_Pit_LecturerLanternfish", Curious },        // it comes to give its lecture
            { "Fish_Pit_DebutanteMandarin", Curious },          // it comes to ask you to dance
            { "Fish_Pit_SoapBoxfish", Shy | Venom },            // it backs away in a froth, and its skin is poison
            { "Fish_Pit_SchoolTetra", Curious },                // the class turns to face you
            { "Fish_Pit_BumblebeeGoby", Shy },                  // it bumbles off to the next flower
            { "Fish_Pit_MatineeFlashlightfish", Curious },      // it comes to show you the picture
            { "Fish_Pit_ClockworkSeahorse", Curious },          // it runs down in front of you to be wound
            { "Fish_Pit_CrumbBlenny", Curious },                // it leads you to the oven
            { "Fish_Pit_DaguerreHatchetfish", Shy },            // it holds still, and then it is gone
            { "Fish_Pit_PorterLionfish", Curious },             // it shows you to your room
            { "Fish_Pit_RinkHalfbeak", Curious },               // it goes round with you
            { "Fish_Pit_SherbetNudibranch", Curious },          // it shows you the tap that works
            { "Fish_Pit_BarberPoleWrasse", Curious },           // next, please
            { "Fish_Pit_TinctureSeahorse", Curious },           // let me see that cut
            { "Fish_Pit_PinstripeGoby", Curious },              // hold still, sir
            { "Fish_Pit_BandsmanCornetfish", Curious },         // a tune for the visitor
            { "Fish_Pit_LineCatfish", Curious },                // putting you through
            { "Fish_Pit_CompositorBlenny", Curious },   // a line for the visitor
            { "Fish_Pit_WaxAngelfish", Curious },      // hold still for your likeness
            { "Fish_Pit_FirehouseMolly", Curious },    // the bell!
            { "Fish_Pit_LoupeGoby", Curious },         // what have we here
            { "Fish_Pit_BowlingPuffer", Curious },     // bowl me
            { "Fish_Pit_MatronWrasse", Curious },      // let me see that
            { "Fish_Pit_ForecastTetra", Curious },     // fair, set fair
            { "Fish_Pit_AldermanGrouper", Curious },   // a few words
            { "Fish_Pit_SparkPlugBlenny", Curious },   // there's your fault
            { "Fish_Pit_ChristeningSprat", Curious },  // I name this diver
            { "Fish_Pit_MillersThumb", Curious },      // feel that
            { "Fish_Pit_ThumbprintLoach", Curious },   // hands like this
            { "Fish_Pit_RaspFilefish", Curious },      // that edge wants truing
            { "Fish_Pit_RosesTetra", Curious },        // hold still, a rose
            { "Fish_Pit_TowpathTench", Curious },      // let me see that
            { "Fish_Pit_ClockingGoby", Curious },      // you're late
            { "Fish_Pit_FancierDragonet", Curious },   // home late, are you
            { "Fish_Pit_PeelFlounder", Curious },      // smell that
            { "Fish_Pit_WickTrimmer", Curious },       // that lamp wants trimming
            { "Fish_Pit_RoundsCardinal", Curious },    // you should be asleep
            { "Fish_Pit_CooperWrasse", Curious },      // that wants tightening
            { "Fish_Pit_EggCowrie", Curious },         // still warm
            { "Fish_Pit_NightCookGurnard", Curious },  // taste this
            { "Fish_Pit_BookmarkPipefish", Curious },  // where were we
            { "Fish_Pit_BellAirGoby", Curious },       // breathe
            { "Fish_Pit_MoonflowerNudibranch", Curious }, // breathe in
            { "Fish_Pit_VeilParrotfish", Curious }, // hold still
            { "Fish_Pit_CradleWrasse", Curious }, // lie down
            { "Fish_Pit_RimecoatSnailfish", Curious }, // keep warm
            { "Fish_Pit_WeddingShrimp", Curious }, // look in
            { "Fish_Pit_WatchmanGrouper", Curious }, // listen
            { "Fish_Pit_BlubberSquatLobster", Curious }, // take it
            { "Fish_Pit_HoarfrostAnemone", Curious }, // stand under
            { "Fish_Pit_EmberLanternshark", Curious }, // follow the light
            { "Fish_Pit_ManOfWarFish", Curious }, // this way
            { "Fish_Pit_AmberSealWorm", Curious }, // hold still
            { "Fish_Pit_AuroraSeaAngel", Curious }, // watch
            { "Fish_Pit_VentCrab", Curious }, // a present
            { "Fish_Pit_CinderBlenny", Curious }, // over here
            { "Fish_Pit_SeepSnailfish", Curious }, // hold on
            { "Fish_Pit_SpringNudibranch", Curious }, // there there
            { "Fish_Pit_SnipeEel", Curious }, // in and out
            { "Fish_Pit_Ribbonfish", Curious }, // watch me
            { "Fish_Pit_IceWorm", Curious }, // for you
            { "Fish_Pit_Lizardfish", Curious }, // be still
            { "Fish_Pit_HumGrunt", Curious }, // hush now
            { "Fish_Pit_CarpenterWrasse", Curious }, // see how it fits
            { "Fish_Pit_PigletSquid", Curious }, // grin
            { "Fish_Pit_NoblePen", Curious }, // for your gloves
            { "Fish_Pit_Mirrorbelly", Curious }, // smile
            { "Fish_Pit_Tonguefish", Curious },  // a coin in the crack
            { "Fish_Pit_Halosaur", Curious },    // a long stillness
            { "Fish_Pit_Flapjack", Curious },    // a cool hand
            { "Fish_Pit_Lancetfish", Curious },  // bite back
            { "Fish_Pit_Kitefin", Curious },     // flown like a kite
            { "Fish_Pit_VelvetWhalefish", Curious },   // the heart's blood
            { "Fish_Pit_Armorhead", Curious },   // a name read aloud
            { "Fish_Pit_Glassfish", Curious },   // a glass seed
            { "Fish_Pit_Sunbather", Curious },   // lain on in the light
            { "Fish_Pit_SaltDoctor", Curious },   // packed with salt
            { "Fish_Pit_Dreamfish", Curious },   // what you wished for
            { "Fish_Pit_GlassPleco", Curious },   // the glass wiped
            { "Fish_Pit_FinderGoatfish", Curious },   // found it
            { "Fish_Pit_HotWaterCowfish", Curious },   // a hot-water bottle
            { "Fish_Pit_PromptWrasse", Curious },   // line!
            { "Fish_Pit_PendulumJelly", Curious },   // tick... tock...
            { "Fish_Pit_StarchartCuttle", Curious },   // the sky
            { "Fish_Pit_SwaddleRay", Curious },   // swaddled
            { "Fish_Pit_LetterPilot", Curious },   // a letter for you
            { "Fish_Pit_ToffeeUrchin", Curious },   // a toffee apple
            { "Fish_Pit_RingmasterLionfish", Curious },   // hup!
            { "Fish_Pit_TeaTrolleyCrab", Curious },   // a cup of tea
            { "Fish_Pit_MidnightSwimmer", Curious },   // a length!
            { "Fish_Pit_TillCrab", Curious },   // ka-ching
            { "Fish_Pit_PointerFlashlight", Curious },   // and that one is...
            { "Fish_Pit_GlitterballPuffer", Curious },   // sparkle
            { "Fish_Pit_DarningSnail", Curious },   // darned
            { "Fish_Pit_GoldStarfish", Curious },   // a gold star
            { "Fish_Pit_RainbowRunner", Curious }, // this way
            { "Fish_Pit_Belemnite", Curious }, // draw
            { "Fish_Pit_Brittlestar", Curious }, // that one
            { "Fish_Pit_HopPipefish", Curious },       // shut your eyes
            { "Fish_Pit_SpinnersGunnel", Curious },    // walk it backwards
            { "Fish_Pit_HoneycombMoray", Curious },    // come in out of the cold
            { "Fish_Pit_Snailfish", Shy },                   // layer eight's new life: it drifts off, slowly
            { "Fish_Pit_BaskingShark", Curious },            // it comes along the road towards whatever is on it, mouth open
            { "Fish_Pit_CirclePuffer", Spines | Venom },     // a puffer: it blows up into a ball of spines, and its flesh is poison
            { "Fish_Pit_Mouthbrooder", Brood },              // a mouth full of eggs
            { "Fish_Pit_KelpDragon", Shy },                  // goes back into the kelp
            { "Fish_Pit_WolfEel", Mend },                    // wolf eels pair for life and tend each other
            { "Fish_Pit_HornShark", Spines },                // the horns on its fins
            // redesign 50 (9 Dec): the ice grotto (all kept) and the glass forest (the ghost shrimp, a copy of the frost
            // krill, is now a ghost glass lizard; the rest kept)
            { "Fish_Pit_FrostshellTurtle", ShellUp },        // head and flippers in under the old ice of its shell
            { "Fish_Pit_Tuskwhale", Alarm },                 // one is hurt and the family is gone under the ice (a frost muskrat since redesign 90; was the tusk whale, a second narwhal)
            { "Fish_Pit_HarpSeal", Shy },                    // back to its hole in the ice
            { "Fish_Pit_FrostKrill", Dazzle },               // the whole cloud flashes blue at once
            { "Fish_Pit_Dunkleosteus", Grip },               // the bone blades shut like shears
            { "Fish_Pit_SnowCrab", Chill },                  // a pinch from a claw as cold as the grotto floor
            { "Fish_Pit_MirrorGar", Curious },               // it comes to show a diver their own face
            { "Fish_Pit_Bellfish", Alarm },                  // it rings, and the others go
            { "Fish_Pit_HollowCod", Shy },                   // the slow school drifts off between the spires
            { "Fish_Pit_ShardPike", Grip },                  // a pike's fine teeth hold
            { "Fish_Pit_GhostShrimp", Shed },                // a glass lizard: the tail breaks off and wriggles
            { "Fish_Pit_Flashlightfish", Dazzle },           // the lids open on two lamps
            // redesign 51 (9 Dec): the sunken city (the cobble crab and the gargoyle ray, copies of the coral-backed crab and
            // the rays, are now a cobble crab (redraw 560) and a gargoyle flying dragon; the rest kept)
            { "Fish_Pit_CobbleCrab", Alarm },                // one shrieks, and the whole street of them runs
            { "Fish_Pit_Archelon", ShellUp },                // under a shell as wide as a cart
            { "Fish_Pit_SergeantMajor", Curious },           // it darts up to a diver by its eggs, and stays
            { "Fish_Pit_LamplighterOctopus", Ink },          // ink, and the lights go out
            { "Fish_Pit_GargoyleRay", Dazzle },              // a flying dragon's yellow throat flag
            { "Fish_Pit_SpanishDancer", Shy },               // it dances off up the street
            // redesign 52 (9 Dec): the whale fall, the brinicle field and the twilight shelf, all kept (the first of their
            // kinds), with ways. The sixgill has none: hunting on sight is its way. The frostshell turtle is above.
            // the whale fall
            { "Fish_Pit_MourningWhale", Mend },              // it comes to the hurt ones, as it comes to the bones
            { "Fish_Pit_SleeperShark", Chill },              // a bite from something as cold as the deep it came up from
            { "Fish_Pit_SquatLobster", Shed },               // it lets go of a claw and is gone
            { "Fish_Pit_GraveHag", Ink },                    // a hagfish's slime, a bucketful at once
            { "Fish_Pit_Megalodon", Grip },                  // what those jaws close on stays closed on
            { "Fish_Pit_Rattail", Shy },                     // back into the dark past the bones
            // the brinicle field
            { "Fish_Pit_FrostRay", Shy },                    // it lies flat, and is gone when looked for
            { "Fish_Pit_Icefish", Chill },                   // clear blood, colder than the water
            { "Fish_Pit_RimeSerpent", Venom },               // a sea serpent's bite
            { "Fish_Pit_LeopardSeal", Grip },                // it holds, and shakes
            { "Fish_Pit_GiantSeaSpider", Leech },            // it drinks through its proboscis
            // the twilight shelf
            { "Fish_Pit_FrostHake", Alarm },                 // the school goes
            { "Fish_Pit_GhostSole", Ink },                   // a puff of silt, and the ghost is gone
            { "Fish_Pit_Hatchetfish", Shy },                 // it hides behind its own belly lights
            { "Fish_Pit_LampJaw", Grip },                    // the needle teeth point inward
            { "Fish_Pit_Lumenfish", Dazzle },                // it flashes all its lights at once
            // redesign 53 (9 Dec): the jellyfish bloom and the amber trench (all kept, with ways) and the aurora shelf (the
            // glimmer squid, a copy of the firefly squid, is now a glimmer mayfly; the rest kept). The liopleurodon and the
            // aurora orca have none: the hunt is their way.
            // the jellyfish bloom
            { "Fish_Pit_LanternJelly", Zap },                // the threads sting a diver who comes too close
            { "Fish_Pit_Mola", Curious },                    // an ocean sunfish comes to look at divers
            { "Fish_Pit_ManOWar", Spines },                  // touch it and its threads sting the hand that did
            { "Fish_Pit_LionsMane", Numb },                  // a lion's mane sting numbs
            { "Fish_Pit_BoxJelly", Venom },                  // a sting that stops hearts
            { "Fish_Pit_Leatherback", Grip },                // spines down its throat hold what it bites
            // the amber trench
            { "Fish_Pit_AmberAmmonite", ShellUp },           // into its coiled shell
            { "Fish_Pit_Anomalocaris", Grip },               // the spiked arms close
            { "Fish_Pit_Orthocone", Ink },                   // ink, and the long shell is gone
            { "Fish_Pit_IronclawScorpion", Venom },          // the tail spike
            { "Fish_Pit_Ichthyosaur", Alarm },               // the pod goes
            // the aurora shelf
            { "Fish_Pit_AuroraStar", Shed },                 // a starfish leaves an arm behind
            { "Fish_Pit_Beluga", Curious },                  // belugas come to look
            { "Fish_Pit_Bowhead", Shy },                     // it sinks away under the shelf
            { "Fish_Pit_AuroraLongneck", Grip },             // a long neck, and teeth that hold
            { "Fish_Pit_GlimmerSquid", Dazzle },             // a mayfly swarm in a lamp, like thrown glass
            // redesign 54 (9 Dec): the brine vents (all kept) and the lava gardens (the cinder crab and the magma wyrm, copies
            // of the coral-backed crab and the rime serpent, are now a cinder bombardier beetle and a magma giant centipede)
            // the brine vents
            { "Fish_Pit_AshTetra", Alarm },                  // the shoal turns all at once, like sparks going up
            { "Fish_Pit_BoilingBream", Shy },                // back into the boiling water where nothing follows
            { "Fish_Pit_PompeiiWorm", ShellUp },             // down into its tube
            { "Fish_Pit_VentEel", Grip },                    // it bites, and holds on
            { "Fish_Pit_EmberGoby", Scald },                 // a bite like a coal
            { "Fish_Pit_YetiCrab", Mend },                   // it waves its farmed arms over a hurt one
            // the lava gardens
            { "Fish_Pit_CinderCrab", Ink },                  // a pistol shrimp's snap: a pop, a flash, boiling water in the face, and gone (redraw 584)
            { "Fish_Pit_EmberIsopod", ShellUp },             // it rolls up in its plates
            { "Fish_Pit_PumiceFish", Spines },               // a puffer swells up rough and spiny
            { "Fish_Pit_LavaNewt", Grip },                   // its jaws hold
            { "Fish_Pit_MagmaWyrm", Scald },                 // a giant centipede's bite burns
            { "Fish_Pit_ObsidianRay", Shock },               // strike the black glass and it cracks in orange sparks
            // redesign 55 (9 Dec): the tar pits (all kept) and the sulphur springs (the brimstone shrimp and the sulphur bell,
            // copies of the frost krill and the jellies, are now a brimstone alkali fly and a sulphur fire beetle). The
            // basilosaurus has none: the hunt is its way.
            // the tar pits
            { "Fish_Pit_TarBeetle", Ink },                   // a diving beetle's milky cloud, and it rows off
            { "Fish_Pit_PitchConch", Shy },                  // it slides off over the tar
            { "Fish_Pit_SpikeSalmon", Alarm },               // the pair goes
            { "Fish_Pit_TarCroc", Grip },                    // a crocodile holds, and rolls
            { "Fish_Pit_PitchLamprey", Leech },              // it fastens on, and feeds
            // the sulphur springs
            { "Fish_Pit_BrimstoneShrimp", Alarm },           // the swarm lets go of the crusts and goes up in bubbles
            { "Fish_Pit_SulphurSlug", Spines },              // the stings in its orange fingers
            { "Fish_Pit_VentOctopus", Shed },                // no ink: it leaves an arm instead
            { "Fish_Pit_SulphurBell", Dazzle },              // a lantern squid flares both lamps in your face (redraw 584)
            { "Fish_Pit_ScalyFoot", ShellUp },               // iron scales and an iron shell
            { "Fish_Pit_Eelpout", Shy },                     // it slides off into the cold water
            // redesign 56 (9 Dec): the pressing dark (all kept) and the bone choir (the choir sea spider, a copy of the giant
            // sea spider, is now a choir tuatara; the rest kept). The dragonfish has none: the hunt is its way.
            // the pressing dark
            { "Fish_Pit_Inkwing", Ink },                     // it leaves a cloud of ink and is gone
            { "Fish_Pit_HushRay", Shy },                     // it is gone before it is seen
            { "Fish_Pit_Fangtooth", Grip },                  // the fangs go into the sockets in its skull, and hold
            { "Fish_Pit_NeedleAngler", Numb },               // what touches the thread goes still
            { "Fish_Pit_BlindMaw", Leech },                  // it swallows, and is fed
            // the bone choir
            { "Fish_Pit_Chorister", Alarm },                 // the choir falls silent and scatters
            { "Fish_Pit_BoneCarp", Shy },                    // it grubs off into the bone sand
            { "Fish_Pit_BoneWorm", Brood },                  // its larvae drift free
            { "Fish_Pit_MarrowEel", Grip },                  // it bites if found, and holds
            { "Fish_Pit_ChoirSpider", Chill },               // a tuatara's bite, as cold as the bones
            { "Fish_Pit_Chimaera", Spines },                 // the venomous spine on its back
            // redesign 57 (9 Dec): the mirror floor (the mirror starfish and the reflection, copies of the aurora starfish
            // and the rays, are now a mirror urchin and a reflection horned frog; the rest kept). The reflection has no
            // way: the ambush is its way (PitAmbush).
            { "Fish_Pit_Twinfish", Mend },                   // the pair: one tends the other
            { "Fish_Pit_PaleSole", Shy },                    // it has no reflection, and keeps off
            { "Fish_Pit_Lookdown", Dazzle },                 // the mirror side turns full on a diver
            { "Fish_Pit_Glassjaw", Grip },                   // the jaw shuts like a glass trap
            { "Fish_Pit_MirrorStar", ShellUp },              // spines flat: a silver stone no blade will open
            // redesign 58 (9 Dec): the unbottom (the unbottom wyrm, a hunting sea serpent like the rime serpent, is now an
            // unbottom gorgonopsid; the rest kept). The gorgonopsid has none: the hunt is its way.
            { "Fish_Pit_Crownfish", Curious },               // it comes to look at divers, as if they belonged to it
            { "Fish_Pit_Drifter", Shy },                     // it drifts back down where nobody has followed
            { "Fish_Pit_Cookiecutter", Leech },              // it twists out a round plug, and is fed
            { "Fish_Pit_StarlessEel", Grip },                // it bites, and holds
            { "Fish_Pit_VampireSquid", Ink },                // a cloud of glowing slime, and it is gone
            // redesign 59 (9 Dec): the glowing curtain (the veil jelly and the cloak squid, copies of the jellies and the
            // cuttles, are now a veil gossamer worm and a cloak spectral bat; the rest kept). The loosejaw has none: the
            // hunt is its way.
            { "Fish_Pit_VeilJelly", Dazzle },                // a cloud of violet sparks off its paddles
            { "Fish_Pit_ChainSiphon", Zap },                 // its threads sting a diver who comes too close
            { "Fish_Pit_Lanternfish", Alarm },               // the cloud breaks up
            { "Fish_Pit_CloakSquid", Grip },                 // the cloak opens and it drops on you, and holds
            { "Fish_Pit_Barreleye", Shy },                   // the green eyes turn, and it is gone
            // redesign 60 (9 Dec): the brine lake (the brine shrimp, the brine crab and the brine skater, copies of the frost
            // krill, the coral-backed crab and the rays, are now a brine fire ant, a brine sanderling and a brine basilisk;
            // the rest kept)
            { "Fish_Pit_BrineShrimp", Venom },               // the raft boils up over a hand, stinging
            { "Fish_Pit_Coelacanth", ShellUp },              // its heavy old scales take the blow
            { "Fish_Pit_BrineCrab", Shy },                   // it runs ahead of you, and runs
            { "Fish_Pit_BrineLeech", Leech },                // it fastens on what is warm, and feeds
            { "Fish_Pit_GoblinShark", Grip },                // the jaws shoot out, and hold
            { "Fish_Pit_BrineSkater", Ink },                 // a slap of brine in the face, and it is gone across the lake
            // redesign 61 (9 Dec): the sponge cathedral (the lattice crab, a copy of the coral-backed crab, is now a lattice
            // carrier shell; the rest kept)
            { "Fish_Pit_LatticeCrab", ShellUp },             // it sets its lattice down over itself and waits
            { "Fish_Pit_SeaPig", Alarm },                    // one startles, and the whole herd shuffles off
            { "Fish_Pit_BasketShrimp", Mend },               // the pair tend each other inside the sponge
            { "Fish_Pit_GlassOctopus", Shy },                // it goes clear, and back into the sponges
            { "Fish_Pit_Rockfish", Spines },                 // the venomous spines go up
            // redesign 62 (9 Dec): the ship graveyard (the barnacle turtle and the wreck wraith, copies of the turtles and
            // the rays, are now a barnacle desmostylus and a wreck potoo; the rest kept; the ghost net's tangle (PitStings) is its way)
            { "Fish_Pit_BarnacleTurtle", Spines },           // strike it and you strike the barnacles, and they cut
            { "Fish_Pit_GoliathGrouper", Curious },          // it comes to boom at visitors
            { "Fish_Pit_Shipworm", Brood },                  // the young bore on out of the dead one's tunnel
            { "Fish_Pit_WreckConger", Grip },                // it takes hold of who looks inside, and pulls
            { "Fish_Pit_WreckWraith", Shy },                 // still as wood, then gone
            // redesign 63 (9 Dec): the kraken's garden (all kept: the kraken and its young, the sperm whale, the flamboyant
            // cuttlefish and the two hunting squid are the first of their kinds; the colossal squid's way is the hunt)
            { "Fish_Pit_Krakenling", Ink },                  // a puff of ink, and it is back among the great tentacles
            { "Fish_Pit_SpermWhale", Mend },                 // the others ring a hurt one, heads out, and nurse it
            { "Fish_Pit_FlamboyantCuttle", Venom },          // its flesh is poison, and so is its bite
            { "Fish_Pit_Kraken", Grip },                     // the arms close, and hold
            { "Fish_Pit_HumboldtSquid", Dazzle },            // the pack flashes red and white
            // redesign 64 (9 Dec): the pearl beds (the pearl starfish, a copy of the aurora starfish, is now a pearl
            // oystercatcher; the rest kept)
            { "Fish_Pit_PearlStar", Alarm },                 // the whole party goes up piping
            { "Fish_Pit_SeaOtter", Curious },                // it floats over to see what you have
            { "Fish_Pit_Pearlfish", Shy },                   // back inside its clam, tail first
            { "Fish_Pit_Nautilus", ShellUp },                // it draws in behind its hood
            { "Fish_Pit_Oarfish", Shed },                    // it lets go the end of its ribbon
            { "Fish_Pit_Cowrie", Brood },                    // it was sitting on its eggs
            // redesign 65 (9 Dec): the prism caves (the glass squid, a copy of the firefly squid, is now a glass springhare; a glass springer blenny since redraw 583;
            // the rest kept)
            { "Fish_Pit_MantisShrimp", Shock },              // its shock stuns (a prism electric catfish since redesign 87)
            { "Fish_Pit_Parrotfish", ShellUp },              // it wraps itself in its cocoon of slime
            { "Fish_Pit_Mandarinfish", Curious },            // it pecks round your feet
            { "Fish_Pit_CombJelly", Dazzle },                // its combs flash every colour at once
            { "Fish_Pit_GlassSquid", Shy },                  // it freezes in the lamp, then is gone
            { "Fish_Pit_CrystalJelly", Zap },                // its threads sting what drifts close
            // redesign 66 (9 Dec): the fossil bed (all kept, each the first of its kind; the xiphactinus's way is the hunt)
            { "Fish_Pit_Trilobite", ShellUp },               // it rolls up into a ball of shell, as in the stone
            { "Fish_Pit_FeatherStar", Shed },                // it leaves a feathered arm and rows off
            { "Fish_Pit_Cladoselache", Curious },            // it patrols over to see what you are
            { "Fish_Pit_Mosasaur", Grip },                   // the long jaws close, and hold
            { "Fish_Pit_Leedsichthys", Shy },                // the gentle giant drifts away from divers
            // redesign 67 (9 Dec): the leviathan's road (the bone sea scorpion, a copy of the ironclaw, is now a bone giant
            // petrel; the rest kept; the leviathan's way is the hunt)
            { "Fish_Pit_BoneScorpion", Ink },                // it spits a jet of reeking stomach oil
            { "Fish_Pit_Pilotfish", Alarm },                 // the whole school scatters
            { "Fish_Pit_Remora", Curious },                  // it comes to see if you are big enough to ride
            { "Fish_Pit_SpiderCrab", Shed },                 // it leaves a long leg behind
            { "Fish_Pit_BlackSwallower", Grip },             // it swallows, and does not let go
            // redesign 68 (9 Dec): the hollow moon (the moon sea spider and the crater crab, copies of the giant sea spider and
            // the coral-backed crab, are now a silver moonrat and a crater lugworm; the rest kept)
            { "Fish_Pit_MoonSpider", Ink },                  // a reek of onions that makes eyes water
            { "Fish_Pit_DustBear", ShellUp },                // it dries up into a barrel and waits it out
            { "Fish_Pit_CraterCrab", Shed },                 // pull it by the tail and you get the tail
            { "Fish_Pit_MoonJelly", Numb },                  // its sting numbs
            { "Fish_Pit_Moonfish", Curious },                // it rises to see what you are
            { "Fish_Pit_Earthshine", Dazzle },               // it glows blue and white, bright as the earth
            // redesign 69 (9 Dec): the black maw (the maw newt and the tooth hermit, copies of the lava newt and the coral-
            // backed crab, are now a maw solifuge and a tooth fangblenny, which still has a viperfish in its tooth one time
            // in ten (PitTricks); the rest kept; the gulper's way is the hunt)
            { "Fish_Pit_MawNewt", Grip },                    // the jaws go in, and saw
            { "Fish_Pit_ToothCleaner", Curious },            // it comes to clean a diver's teeth too
            { "Fish_Pit_TongueBiter", Leech },               // it fastens on, and feeds
            { "Fish_Pit_Viperfish", Dazzle },                // the blue belly lights flare
            { "Fish_Pit_ToothHermit", Venom },               // the fangs numb, then dull the sense
            // redesign 70 (9 Dec): the drowned sky (the sky ray, the cloud whale, the storm eel and the rain jelly, copies of
            // the rays, the mourning whale, the eels and the jellies, are now a sky flying snake, a cloud ankylosaurus, a storm
            // deinonychus and a rain pitohui, whose poison feathers still sting (PitStings) and still shine (PitGlow); the
            // featherfin and the owlfish kept; the owlfish's way is the hunt)
            { "Fish_Pit_SkyRay", Shy },                      // gone off the edge of a bank as soon as a diver climbs up
            { "Fish_Pit_Featherfin", Alarm },                // the whole flock goes up
            { "Fish_Pit_CloudWhale", Spines },               // whatever hits it, the tail club comes round
            { "Fish_Pit_StormEel", Grip },                   // pinned under the sickle claw
            { "Fish_Pit_RainJelly", Numb },                  // a peck from one numbs too
            // redesign 71 (9 Dec): the beating heart (the pulse crab, the corpuscle, the heart jelly and the vein eel, copies of
            // the coral-backed crab, the ocean sunfish, the jellies and the eels, are now a pulse flea, a corpuscle water
            // penny, a bleeding-heart dove and a vein Gila monster; the bloodworm and the white cell kept; the white cell's
            // way is the hunt, with the pack)
            { "Fish_Pit_Bloodworm", Ink },                   // it bleeds a red cloud into the water
            { "Fish_Pit_PulseCrab", Alarm },                 // the lot of them are off, beat or no beat
            { "Fish_Pit_Corpuscle", ShellUp },               // it clamps itself down flat
            { "Fish_Pit_HeartJelly", Mend },                 // its mate stays with it and preens it
            { "Fish_Pit_VeinEel", Venom },                   // it holds, and chews the venom in
            // redesign 72 (9 Dec): the drowned hall (the marble crab, the mosaic fish, the hall warden, the plinth octopus and the
            // sexton crab, copies of the coral-backed crab, the shoaling fish, the sea reptiles and the octopuses, are now a
            // marble fairy tern, a mosaic quail (it still cleans the mosaics, PitTricks), a hall entelodont, a plinth baboon
            // (still the statue that moves, PitAmbush; the ambush is its way) and a sexton naked mole-rat (still tidies the
            // hall, PitTidy); the red-lipped batfish kept)
            { "Fish_Pit_MarbleCrab", Shy },                  // up and gone, and the egg stays where it is
            { "Fish_Pit_MosaicFish", Alarm },                // the whole covey bursts up at once
            { "Fish_Pit_Batfish", Curious },                 // it walks over on its fins to look
            { "Fish_Pit_HallWarden", Grip },                 // the bone-cracking jaws hold
            { "Fish_Pit_Sexton", Mend },                     // the colony tends its own
            // redesign 73 (9 Dec): the drowned library (the page louse, the archivist turtle, the shelf moray and the candle
            // jelly, copies of the ember isopod, the turtles, the night moray and the jellies, are now a page cockroach, an
            // archivist giant anteater, a shelf book scorpion (still comes out of the books, PitAmbush; the ambush is its
            // way; still hunts the page creatures, PitHunt) and a candle honeyguide; the quillfish and ink squid kept)
            { "Fish_Pit_PageLouse", Alarm },                 // they all go at once, every way
            { "Fish_Pit_Quillfish", Shy },                   // it slips between the pages
            { "Fish_Pit_Archivist", Grip },                  // it takes hold, and does not let go (an orangutan since redesign 76, a frogfish since redraw 581)
            { "Fish_Pit_InkSquid", Ink },                    // a cloud of ink, like a spilt well
            { "Fish_Pit_CandleJelly", Curious },             // it follows divers about, calling
            // redesign 74 (9 Dec): the glass garden (the glass snail, the jewelfish and the light-eater, copies of the conches,
            // the shoaling fish and the sea slugs, are now a glass kakapo, a jewel treehopper (still glows, PitGlow, now
            // green-gold) and a light-eater aye-aye (still drinks the light, and its dish does, PitGlow); the petal angel,
            // the shard mantis and the glass eel kept; the shard mantis hunts, and has no way; a shard lancetfish since redesign 87)
            { "Fish_Pit_PetalAngel", Mend },                 // it drinks from the flowers, and they heal it (a petal hoverfly since redesign 89)
            { "Fish_Pit_GlassSnail", Curious },              // it walks up to divers to look at them
            { "Fish_Pit_Jewelfish", Dazzle },                // they jump all at once, and the helmets flash
            { "Fish_Pit_Lighteater", Shy },                  // it goes off into the dark if a lamp comes near
            { "Fish_Pit_GlassEel", Alarm },                  // the whole glass run scatters
            // redesign 75 (9 Dec): the field of bells (the brass crab, the rust star, the clapper fish, the helmet eel and the
            // porthole octopus, copies of the crabs, the starfish, the ocean sunfish, the coiling eels and the octopuses, are
            // now a brass ostrich (still leaves steel, PitKeepsakes: the brass it swallowed), a rust okapi, a clapper
            // oropendola, a helmet giant water bug (still the night hunter) and a porthole jumping spider; the bell ringer kept)
            { "Fish_Pit_BrassCrab", Dazzle },                // it spreads its wings and flashes the white plumes
            { "Fish_Pit_RustStar", Shy },                    // it hears divers coming and is gone among the bells
            { "Fish_Pit_Clapper", Alarm },                   // the colony bursts out of the bells, all of them ringing
            { "Fish_Pit_HelmetEel", Venom },                 // what it injects turns flesh to soup
            { "Fish_Pit_BellRinger", Numb },                 // a knock from that head rings like a bell, and numbs
            { "Fish_Pit_PortholeOctopus", Curious },         // it turns its whole head to follow a diver, and jumps closer
            // redesign 76 (9 Dec): the egg orchard (the pruner crab, the brood eel and the egg warden, copies of the crabs,
            // the coiling eels and the hunting sharks, are now a pruner crossbill, a brood oviraptor (still goes for whoever
            // takes the eggs at night, PitOrchard) and an egg warden bush dog (still the night hunter; no way); the egg thief,
            // the nursemaid shrimp, the hatchlings and the egg mother kept; the hatchlings still grow into anything; the egg
            // mother lays hatchlings, PitOrchard, and that is her way: Brood would make more egg mothers)
            { "Fish_Pit_EggThief", Alarm },                  // the gang scatters
            { "Fish_Pit_NursemaidShrimp", Mend },            // they lick each other clean as they lick the eggs
            { "Fish_Pit_PrunerCrab", Curious },              // it comes to sit on a held-out hand
            { "Fish_Pit_Hatchling", Shy },                   // the cloud of them melts away
            { "Fish_Pit_BroodEel", Dazzle },                 // it spreads its barred arms wide
            // redesign 77 (9 Dec): the upside-down sea (the keel shark, a copy of the hunting sharks, is now a keel ogre-faced
            // spider, still the night hunter, no way; the upside-down catfish, the blue dragon (still stings, PitStings), the
            // blue button, the upside-down jelly, the moon-gazer (still shows divers the moon below, PitUnderside) and the
            // evening ray (the rare visitor, no way; it still thickens the bubbles) kept; it is the evening gourami since redesign 86)
            { "Fish_Pit_UpsideDownCatfish", Alarm },         // the shoal scatters, belly-up
            { "Fish_Pit_BlueDragon", Spines },               // the stings it stole sting whoever touches it
            { "Fish_Pit_BlueButton", Zap },                  // its fringe stings whoever drifts beside it
            { "Fish_Pit_CassiopeaJelly", Ink },              // it lets go a cloud of stinging slime
            { "Fish_Pit_MoonGazer", Curious },               // it hangs beside divers, and shows them the moon below
            // redesign 78 (9 Dec): the drowned kitchen (the pot hermit, the ladle eel and the steam jelly, copies of the crabs,
            // the coiling eels and the jellies, are now a pot vinegaroon, a ladle shoveler and a steam luna moth; the
            // sugarfish, the scullion, the cleaver prawn (the hunter; no way) and the stockpot turtle (the rare visitor; it is
            // still smelled, and still gives its meals, PitKitchen and PitKeepsakes) kept)
            { "Fish_Pit_PotHermit", Ink },                   // a mist of vinegar, stinging the eyes
            { "Fish_Pit_Sugarfish", Alarm },                 // the shoal scatters off the shelves
            { "Fish_Pit_LadleEel", Curious },                // it comes paddling over for scraps
            { "Fish_Pit_Scullion", Shy },                    // the dozens of them slip away under the stoves
            { "Fish_Pit_SteamJelly", Dazzle },               // it flashes its eyespots and is gone
            { "Fish_Pit_StockpotTurtle", Scald },            // the stockpot on its back is simmering
            // redesign 79 (9 Dec): the wishing floor (the bucket crab, the rope eel, the wish jelly, the penny shark and the coin
            // grubber, copies of the crabs, the coiling eels, the jellies and the hunting sharks, are now a bucket sandgrouse,
            // a rope gordian worm, a wish puffin, a penny gharial (still rattles with coins and hunts at night, PitWishes, and
            // still has silver and a blank coin in it, PitKeepsakes; no way) and a coin sengi; the coinfish and the penny
            // turtle (the rare visitor) kept)
            { "Fish_Pit_Coinfish", Dazzle },                 // the shoal flickers like new coins
            { "Fish_Pit_BucketCrab", Mend },                 // it carries water in its feathers to the hurt
            { "Fish_Pit_RopeEel", Grip },                    // it wraps round whatever takes hold of it
            { "Fish_Pit_WishJelly", Alarm },                 // the flock bursts up in a rain of coins
            { "Fish_Pit_Grubber", Shy },                     // it is gone along its runs in a flash
            { "Fish_Pit_PennyTurtle", Spines },              // the tusks (a penny warthog since redesign 88; was ShellUp)
            // redesign 80 (9 Dec): the upturned aquarium (the tank jelly and the turnkey crab, copies of the jellies and the
            // crabs, are now a tank barn owl (a tank owl skate since redraw 583) and a turnkey dimetrodon (still the night hunter the tanks do not stop, PitAquarium,
            // and still gives up the key, PitKeepsakes; no way); the gawper, the glass-licker, the docent, the snorer and the
            // curator ray (the rare visitor; no way; it still inspects and labels divers) kept; a curator ibis since redesign 87)
            { "Fish_Pit_Gawper", Curious },                  // it looks at the diver instead of the tanks
            { "Fish_Pit_GlassLicker", ShellUp },             // an armoured catfish, it clamps down under its plates
            { "Fish_Pit_Docent", Mend },                     // it tends the shoal it leads
            { "Fish_Pit_TankJelly", Shy },                   // it is simply not there any more
            { "Fish_Pit_Snorer", Spines },                   // woken, it raises the spines of its back
            // redesign 81 (9 Dec): the drowned theatre (the curtain jelly, the prompt crab, the ghost-light jelly, the understudy
            // and the footlight snail, copies of the jellies, the crabs, the hunting sharks and the conches, are now a curtain
            // golden pheasant (a pheasant betta since redraw 583; still comes down at the interval with the ice creams), a prompt gourami (still prompts), a
            // ghost-light fennec (still shows the ghosts; no way, so it stays by the stage), an understudy margay (still the
            // night hunter that performs alone; no way) and a footlight firefly (still leaves its lantern for a footlight);
            // the usherfish and the diva (the rare visitor; no way) kept; PitStage)
            { "Fish_Pit_Usherfish", Mend },                  // it sees the hurt to their seats
            { "Fish_Pit_CurtainJelly", Alarm },              // the whole row bursts up in a swirl of tails
            { "Fish_Pit_PromptCrab", Curious },              // it follows whoever is new on the stage, listening
            { "Fish_Pit_FootlightSnail", Dazzle },           // the whole line flashes
            // redesign 82 (9 Dec): the drowned menagerie (the escapologist octopus and the menagerie tiger shark, copies of the
            // octopuses and the hunting sharks, are now an escapologist spiny mouse (a spiny eel since redraw 583; still picks the cage locks at night) and
            // a man-eater dhole (still the night hunter, fed at seven and cowed by old jumbo; no way); the keeper wrasse (no
            // Shy: divers follow it), the peanut crab, the sawdust flounder, the bars eel and old jumbo (the rare visitor;
            // no way, so divers can pat him) kept; PitMenagerie)
            { "Fish_Pit_KeeperWrasse", Mend },               // it cleans the hurt as it cleans the cages
            { "Fish_Pit_PeanutCrab", ShellUp },              // it shuts up like a monkey nut
            { "Fish_Pit_SawdustFlounder", Ink },             // it kicks up a cloud of sawdust and is gone in it
            { "Fish_Pit_Escapologist", Shed },               // it leaves a sleeve of slime in the hand and slips off without it
            { "Fish_Pit_BarsEel", Grip },                    // the bar takes hold back
            // redesign 83 (9 Dec): the drowned lighthouse (the stair eel and the wick octopus, copies of the coiling eels and
            // the octopuses, are now a stair wallcreeper (still leads divers down the stair, counting) and a wick firehawk
            // (still lights a stair in fog, still leaves a wick-light); the lens jelly, the foghorn cod, the beam ray, the
            // wrecker angler (the night hunter; no way) and the lightkeeper (the rare visitor; no way, so divers can keep
            // beside it) kept; PitLighthouse)
            { "Fish_Pit_LensJelly", Dazzle },                // the lamp at its middle flares
            { "Fish_Pit_FoghornCod", Alarm },                // it lows, and every cod about goes
            { "Fish_Pit_StairEel", Curious },                // it waits on the next step for whoever follows
            { "Fish_Pit_Wickfish", Scald },                  // the lit stick in its talons
            { "Fish_Pit_BeamRay", Numb },                    // a numbing sting
            // redesign 84 (9 Dec): the open eye (the cataract jelly, a copy of the jellies, is now a cataract slime mould; the
            // lash mite, the tearfish, the floater, the lid crab (the night hunter) and the sandmonger kept; PitEye)
            { "Fish_Pit_LashMite", Alarm },                  // one is touched and the whole fan of lashes empties
            { "Fish_Pit_Tearfish", Mend },                   // tears wash a wound clean
            { "Fish_Pit_Floater", Shy },                     // look straight at it and it is always off to one side
            { "Fish_Pit_CataractJelly", Leech },             // it spreads over what it touches and feeds on it
            { "Fish_Pit_LidCrab", ShellUp },                 // its shell shuts over its face like a lid
            { "Fish_Pit_Sandmonger", Ink },                  // a puff of grit from its pouch
        };

        public static int Of(Thing t)
        {
            FishPawn f = t as FishPawn;
            if (f == null || f.Fish == null) return 0;
            int w;
            return ways.TryGetValue(f.Fish.defName, out w) ? w : 0;
        }

        public static int Of(string defName)
        {
            int w;
            return defName != null && ways.TryGetValue(defName, out w) ? w : 0;
        }

        static bool InPit(Map map)
        {
            if (map == null) return false;
            try { return CesspitLayers.DepthOf(map) >= 1 || Cesspit.IsSurface(map); }
            catch (Exception) { return false; }
        }

        static bool busy;
        static readonly Dictionary<int, int> shellUntil = new Dictionary<int, int>();
        static readonly HashSet<int> shed = new HashSet<int>();

        static bool Melee(DamageInfo d, Pawn by, Pawn victim)
        {
            return d.Def != null && !d.Def.isRanged && !d.Def.isExplosive && by != null && by.Spawned && victim.Spawned && by.Map == victim.Map && by.Position.InHorDistOf(victim.Position, 2.1f);
        }

        static void Stun(Pawn p, int ticks, Thing by)
        {
            if (p != null && !p.Dead && p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(ticks, by, false, true);
        }

        static void Flee(Pawn p, Thing from, float dist)
        {
            if (p == null || p.jobs == null || p.Downed || p.Dead || from == null || !p.Spawned) return;
            if (p.CurJobDef == JobDefOf.Flee) return;
            IntVec3 to = CellFinderLoose.GetFleeDest(p, new List<Thing> { from }, dist);
            if (to.IsValid && to != p.Position) p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Flee, to, from), JobCondition.InterruptForced);
        }

        // ------------------------------------------------------------------ before a blow lands (FishPawn.PreApplyDamage)
        public static void Before(FishPawn f, ref DamageInfo d)
        {
            try
            {
                if ((Of(f) & ShellUp) == 0) return;
                int until;
                if (shellUntil.TryGetValue(f.thingIDNumber, out until) && Find.TickManager.TicksGame < until)
                    d.SetAmount(d.Amount * 0.5f);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] PitWays.Before: " + e, 81224373); }
        }

        // ------------------------------------------------------------------ a blow (FishGrade.Damage_Post)
        // by hit victim, or victim was hurt by by (either may be one of ours)
        public static void OnDamage(Pawn victim, DamageInfo d)
        {
            if (busy || victim == null) return;
            Pawn by = d.Instigator as Pawn;
            try { Grouper(victim as FishPawn, by); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the sleepy grouper: " + e, 81224386); }
            int hit = by == null || by == victim ? 0 : Of(by);
            int hurt = Of(victim);
            if (hit == 0 && hurt == 0) return;
            if (!InPit(victim.MapHeld)) return;
            busy = true;
            try
            {
                if (hit != 0 && !victim.Dead && Melee(d, by, victim)) Bite(by, hit, victim);
                if (hurt != 0 && !victim.Dead && victim.Spawned) Hurt((FishPawn)victim, hurt, by, d);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] PitWays.OnDamage: " + e, 81224374); }
            finally { busy = false; }
        }

        static void Bite(Pawn by, int w, Pawn victim)
        {
            if (by.def.defName == "Fish_Pit_BrineShark") SaltBite(victim);
            if ((w & Venom) != 0) HealthUtility.AdjustSeverity(victim, HediffDefOf.ToxicBuildup, 0.05f);
            if ((w & Numb) != 0) HealthUtility.AdjustSeverity(victim, HediffDefOf.Anesthetic, 0.06f);
            if ((w & Chill) != 0 && !PitNewtHide.Warms(victim)) HealthUtility.AdjustSeverity(victim, HediffDefOf.Hypothermia, 0.04f);     // a lava newt's hide in the pack (round 1191)
            if ((w & Scald) != 0 && !victim.Dead) victim.TakeDamage(new DamageInfo(DamageDefOf.Burn, 3f, 0f, -1f, by));
            if ((w & Grip) != 0 && !victim.Dead)
            {
                Stun(victim, GripTicks, by);
                if (victim.Spawned) MoteMaker.ThrowText(victim.DrawPos, victim.Map, "Held!", new Color(1f, 0.85f, 0.6f), 2f);
            }
            if ((w & Leech) != 0 && by.health != null)
            {
                Hediff_Injury worst = null;
                List<Hediff> hs = by.health.hediffSet.hediffs;
                for (int i = 0; i < hs.Count; i++)
                {
                    Hediff_Injury inj = hs[i] as Hediff_Injury;
                    if (inj != null && (worst == null || inj.Severity > worst.Severity)) worst = inj;
                }
                if (worst != null) worst.Heal(3f);
            }
        }

        // ------------------------------------------------------------------ the brine shark's bite cures (round 1301)
        // Its saw is toothed with salt: whatever it opens does not bleed, the salt packs it shut (every bleeding wound
        // not yet tended is tended, roughly), but the bitten is salted through and thirsty for a day.
        public const string SaltBitten = "OS_PitSaltBitten";

        static void SaltBite(Pawn victim)
        {
            if (victim == null || victim.Dead || victim.health == null) return;
            List<Hediff> hs = victim.health.hediffSet.hediffs;
            bool salted = false;
            for (int i = 0; i < hs.Count; i++)
            {
                Hediff_Injury inj = hs[i] as Hediff_Injury;
                if (inj == null || inj.IsTended() || !inj.Bleeding) continue;
                inj.Tended(Rand.Range(0.25f, 0.45f), 0.45f, 0);
                salted = true;
            }
            HediffDef thirst = DefDatabase<HediffDef>.GetNamedSilentFail(SaltBitten);
            if (thirst == null) return;
            Hediff had = victim.health.hediffSet.GetFirstHediffOfDef(thirst);
            if (had != null)
            {
                HediffComp_Disappears gone = had.TryGetComp<HediffComp_Disappears>();
                if (gone != null) gone.ticksToDisappear = 60000;
            }
            else victim.health.AddHediff(thirst);
            if (salted && victim.Spawned) MoteMaker.ThrowText(victim.DrawPos, victim.Map, "Salted shut", new Color(0.92f, 0.85f, 0.82f), 2.5f);
        }

        static void Hurt(FishPawn f, int w, Pawn by, DamageInfo d)
        {
            bool melee = by != null && Melee(d, by, f);
            if ((w & ShellUp) != 0 && !f.Downed)
            {
                int now = Find.TickManager.TicksGame, until;
                if (!shellUntil.TryGetValue(f.thingIDNumber, out until) || now >= until)
                {
                    shellUntil[f.thingIDNumber] = now + ShellTicks;
                    MoteMaker.ThrowText(f.DrawPos, f.Map, "shut tight", 2f);
                }
            }
            if ((w & Spines) != 0 && melee && !by.Dead) by.TakeDamage(new DamageInfo(DamageDefOf.Stab, 3f, 0.2f, -1f, f));
            if ((w & Shock) != 0 && melee)
            {
                Stun(by, ShockTicks, f);
                FleckMaker.ThrowMicroSparks(by.DrawPos, by.Map);
            }
            if ((w & Dazzle) != 0 && by != null && by.Spawned && by.Map == f.Map && by.Position.InHorDistOf(f.Position, DazzleRange))
            {
                Stun(by, DazzleTicks, f);
                MoteMaker.ThrowText(by.DrawPos, by.Map, "dazzled!", new Color(1f, 0.6f, 0.4f), 2f);
            }
            if (f.Dead || f.Downed) return;
            if ((w & Ink) != 0 && by != null && by.Spawned)
            {
                if (melee) Stun(by, InkTicks, f);
                MoteMaker.ThrowText(f.DrawPos, f.Map, f.Fish != null && f.Fish.defName == "Fish_Pit_Sunsucker" ? "sand!" : "ink!", new Color(0.3f, 0.3f, 0.45f), 2f);
                Flee(f, by, 16f);
            }
            if ((w & Shed) != 0 && !shed.Contains(f.thingIDNumber) && f.Fish != null)
            {
                shed.Add(f.thingIDNumber);
                Thing piece = ThingMaker.MakeThing(f.Fish);
                piece.stackCount = 1;
                GenPlace.TryPlaceThing(piece, f.Position, f.Map, ThingPlaceMode.Near);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "shed!", 2f);
                if (by != null) Flee(f, by, 18f);
            }
            if ((w & Alarm) != 0)
            {
                Thing from = (Thing)by ?? f;
                IReadOnlyList<Pawn> all = f.Map.mapPawns.AllPawnsSpawned;
                for (int i = 0; i < all.Count; i++)
                {
                    Pawn k = all[i];
                    if (k == f || k.def != f.def || k.Dead || k.Downed || k.Faction != f.Faction || !k.Position.InHorDistOf(f.Position, AlarmRange)) continue;
                    Flee(k, from, 14f);
                }
                if (by != null) Flee(f, by, 14f);
            }
        }

        // ------------------------------------------------------------------ a death (FishGrade.Kill_Pre)
        public static void OnDeath(Pawn p)
        {
            try { Twin(p as FishPawn); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the twinfish: " + e, 81224385); }
            try
            {
                FishPawn f = p as FishPawn;
                if (f == null || !f.Spawned || f.Faction != null || (Of(f) & Brood) == 0 || !InPit(f.Map)) return;
                PawnKindDef kind = f.kindDef;
                if (kind == null) return;
                IntVec3 at = f.Position;
                Map map = f.Map;
                if (born.Contains(f.thingIDNumber)) return;      // the young do not carry young of their own
                int kin = 0;
                IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
                for (int i = 0; i < all.Count; i++) if (all[i].def == f.def && !all[i].Dead) kin++;
                if (kin > BroodCap) return;
                int made = 0;
                for (int i = 0; i < BroodCount; i++)
                {
                    Pawn young = PawnGenerator.GeneratePawn(kind, null);
                    IntVec3 c = CellFinder.RandomClosewalkCellNear(at, map, 2);
                    GenSpawn.Spawn(young, c, map);
                    born.Add(young.thingIDNumber);
                    made++;
                }
                if (made > 0) Messages.Message("The " + f.LabelNoCount + " is dead, and the young it carried swim free.", new LookTargets(at, map), MessageTypeDefOf.NeutralEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] PitWays.OnDeath: " + e, 81224375); }
        }

        // ------------------------------------------------------------------ THE SLEEPY GROUPER (round 1129)
        // It hardly moves; it wakes to swallow. Hurt, it wakes for good and angry, once: if a weed sprite is near it
        // swallows that first ("gulp", and it is the better for it), then it turns on whoever is about (a manhunter
        // until it calms down).
        public const string GrouperDef = "Fish_Pit_SleepyGrouper", Sprite = "Fish_Pit_WeedSprite";
        static readonly HashSet<int> woken = new HashSet<int>();

        static void Grouper(FishPawn g, Pawn by)
        {
            if (g == null || by == null || by == g || g.Dead || g.Downed || !g.Spawned || g.Fish == null || g.Fish.defName != GrouperDef) return;
            if (woken.Contains(g.thingIDNumber) || g.InMentalState || !InPit(g.Map)) return;
            if (woken.Count > 500) woken.Clear();
            woken.Add(g.thingIDNumber);
            Map map = g.Map;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn s = all[i] as FishPawn;
                if (s == null || s.Dead || s.Fish == null || s.Fish.defName != Sprite || !s.Position.InHorDistOf(g.Position, 4f)) continue;
                s.Destroy(DestroyMode.Vanish);
                MoteMaker.ThrowText(g.DrawPos, map, "gulp", new Color(0.7f, 0.85f, 0.6f), 2.5f);
                List<Hediff> hs = g.health.hediffSet.hediffs;
                float heal = 8f;
                for (int j = hs.Count - 1; j >= 0 && heal > 0f; j--)
                {
                    Hediff_Injury inj = hs[j] as Hediff_Injury;
                    if (inj == null) continue;
                    float h = Mathf.Min(heal, inj.Severity);
                    inj.Heal(h);
                    heal -= h;
                }
                break;
            }
            MoteMaker.ThrowText(g.DrawPos + new Vector3(0f, 0f, 0.4f), map, "it wakes!", new Color(1f, 0.6f, 0.4f), 3f);
            if (g.mindState != null && g.mindState.mentalStateHandler != null)
                g.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.Manhunter, null, true);
        }

        // ------------------------------------------------------------------ THE TWINFISH (round 1128)
        // Twinfish go in pairs, the same above and below. When one dies its twin (the nearest other within TwinRange)
        // bolts, far and fast. If the twin is taken too within the hour, the pair is matched: one more twinfish is
        // left with it, the way a matched pair is worth more than two odd ones.
        public const string Twinfish = "Fish_Pit_Twinfish";
        public const float TwinRange = 25f;
        public const int PairTicks = 2500;
        static readonly Dictionary<int, int> widowed = new Dictionary<int, int>();

        static void Twin(FishPawn f)
        {
            if (f == null || !f.Spawned || f.Fish == null || f.Fish.defName != Twinfish || !InPit(f.Map)) return;
            Map map = f.Map;
            int now = Find.TickManager.TicksGame, at;
            if (widowed.TryGetValue(f.thingIDNumber, out at))
            {
                widowed.Remove(f.thingIDNumber);
                if (now - at <= PairTicks)
                {
                    Thing extra = ThingMaker.MakeThing(f.Fish);
                    GenPlace.TryPlaceThing(extra, f.Position, map, ThingPlaceMode.Near);
                    Messages.Message("Both twinfish of a pair, taken within the hour: a matched pair, worth more together than two odd ones.", new LookTargets(extra), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            FishPawn twin = null;
            float best = TwinRange;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn k = all[i] as FishPawn;
                if (k == null || k == f || k.Dead || k.Downed || k.Fish == null || k.Fish.defName != Twinfish) continue;
                float dd = k.Position.DistanceTo(f.Position);
                if (dd < best) { best = dd; twin = k; }
            }
            if (twin == null) return;
            if (widowed.Count > 200) widowed.Clear();
            widowed[twin.thingIDNumber] = now;
            MoteMaker.ThrowText(twin.DrawPos, map, "its twin!", new Color(0.8f, 0.85f, 0.95f), 3f);
            Flee(twin, f, 30f);
        }

        // ------------------------------------------------------------------ while it is about (every 250 ticks, PitHunt)
        public static void Tick(Map map)
        {
            if (ways.Count == 0) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Faction != null) continue;
                int w = Of(f);
                if ((w & (Zap | Shy | Mend | Curious)) == 0) continue;
                try
                {
                    if ((w & Mend) != 0) Tend(f, all);
                    if (ours.Count == 0 || f.InMentalState) continue;
                    Pawn near = Nearest(f, ours);
                    if (near == null) continue;
                    float dist = near.Position.DistanceTo(f.Position);
                    if ((w & Zap) != 0 && dist <= 1.5f && Rand.Chance(0.35f))
                    {
                        Stun(near, ZapTicks, f);
                        FleckMaker.ThrowMicroSparks(near.DrawPos, map);
                        MoteMaker.ThrowText(near.DrawPos, map, "Zap!", new Color(0.7f, 0.9f, 1f), 2f);
                    }
                    if ((w & Shy) != 0 && dist <= ShyRange && !PitPaddle.Calm(f, near)) Flee(f, near, 12f);     // not shy of a paddler keeping still (PitPaddle, round 1551)
                    else if ((w & Curious) != 0 && dist <= CuriousRange && dist > 2.5f && f.jobs != null && f.CurJobDef != JobDefOf.Flee)
                    {
                        IntVec3 to = CellFinder.RandomClosewalkCellNear(near.Position, map, 2);
                        if (to.IsValid && to != f.Position) f.jobs.StartJob(JobMaker.MakeJob(JobDefOf.GotoWander, to), JobCondition.InterruptOptional);
                    }
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] PitWays.Tick: " + e, 81224376); }
            }
        }

        static Pawn Nearest(Pawn f, IReadOnlyList<Pawn> ours)
        {
            Pawn best = null;
            float bd = 999f;
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn d = ours[j];
                if (d.Dead || d.Map != f.Map) continue;
                float dd = d.Position.DistanceTo(f.Position);
                if (dd < bd) { bd = dd; best = d; }
            }
            return best;
        }

        static void Tend(FishPawn f, IReadOnlyList<Pawn> all)
        {
            for (int i = 0; i < all.Count; i++)
            {
                Pawn k = all[i];
                if (k == f || k.def != f.def || k.Dead || k.health == null || !k.Position.InHorDistOf(f.Position, MendRange)) continue;
                List<Hediff> hs = k.health.hediffSet.hediffs;
                for (int j = 0; j < hs.Count; j++)
                {
                    Hediff_Injury inj = hs[j] as Hediff_Injury;
                    if (inj == null) continue;
                    inj.Heal(2f);
                    MoteMaker.ThrowText(k.DrawPos, k.Map, "tended", 1.5f);
                    return;
                }
            }
        }
    }
}
