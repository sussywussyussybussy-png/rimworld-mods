using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// NIGHT AND DAY (round 2 of the perfect cesspit; the user, 11 Dec: "make some layers outright transform when it's night
// vs day"). At dusk the places change, and at dawn they change back:
//  - the drowned fairground lights up: the big wheel's bulbs, the prize stalls' strings of lights, lamplight in the
//    showmen's wagons. Not in the cesspit's winter, when the fair is shut (PitFair);
//  - the lighthouse lantern is lit; the station tea room rolls up its shutter for the last train;
//  - the bandstand's music stands get their little lamps; the iron lampposts of the park and the drowned streets come
//    on one after another; some of the cars never collected put their headlamps on (always the same ones);
//  - lamplight in the narrowboats on the canal; fires in the hearths of the drowned town; the great egg glows and the
//    shape in it shows; a lantern stands in a dinghy in the ship graveyard;
//  - the curtain over the chamber of horrors is drawn back; the coats vanish from the school's pegs (the children
//    have them: PitSchoolSouls) and are back in the morning.
// A thing is swapped for its night version (CesspitNight.xml: the same size and passability, another texture, a light)
// where it stands, a share of them every 250 ticks so the lights come on one after another. Nothing is saved: the
// things on the map are the state. A message at the first dusk of a dive. Ticked from PitHunt. C# 5.

namespace OpenSeas
{
    public static class PitNightShift
    {
        public const float Step = 0.35f;            // of the things still to change, the share that changes every 250 ticks

        class Shift
        {
            public readonly string day, night, dusk, dawn;
            public readonly float share;             // of the day things, the share that change (always the same ones)
            public readonly bool winterOff;
            public Shift(string day, string night, float share, bool winterOff, string dusk, string dawn)
            { this.day = "OS_PitFeature_" + day; this.night = "OS_PitFeature_" + night; this.share = share; this.winterOff = winterOff; this.dusk = dusk; this.dawn = dawn; }
        }

        static readonly Shift[] Shifts =
        {
            new Shift("BigWheel", "BigWheelLit", 1f, true, "Dusk at the drowned fairground, and the lights are coming on: the bulbs round the big wheel, the strings along the stalls, the lamps in the showmen's wagons. The wheel has begun to turn. There is nobody to work it.", null),
            new Shift("PrizeStall", "PrizeStallLit", 1f, true, null, null),
            new Shift("ShowmansEngine", "ShowmansEngineLit", 1f, true, null, null),          // round 105: the fair's engines run at night
            new Shift("ShowmansWagon", "ShowmansWagonLit", 1f, true, null, null),
            new Shift("LanternPane", "LanternPaneLit", 1f, false, "Dusk, and the drowned lighthouse has lit its lamp. The tanks are dry and the keeper is long gone. The beam goes round over the water anyway.", null),
            new Shift("TeaShutter", "TeaShutterOpen", 1f, false, "Dusk at the drowned station: the tea room's shutter has gone up with a rattle, the urn is on, the cups are set out on their saucers. Open for the last train.", null),
            new Shift("MusicStand", "MusicStandLit", 1f, false, "Dusk in the drowned park: the little lamps have come on over the music stands on the bandstand, and the lampposts along the avenues, one after another. The music is open at a waltz.", null),
            new Shift("MotorCar", "MotorCarLit", 0.25f, false, "Dusk at the drowned garage, and some of the cars that were never collected have put their headlamps on. Engines cold. The same ones as last night.", null),
            new Shift("Taxicab", "TaxicabLit", 1f, false, "Dusk outside the drowned hotel, and the cabs on the rank have put their lamps on, FOR HIRE, every one, their drivers still in at their tea.", null),
            new Shift("ReflectedChair", "ReflectedSitter", 0.6f, false, "Dusk at the drowned barber's. In the shops on the other side of the mirrors somebody has sat down in most of the chairs, under a white cape, face to the glass, waiting to be seen to.", "Morning at the drowned barber's, and the chairs in the mirrors are empty again."),
            new Shift("WatchDesk", "WatchDeskLit", 1f, false, null, null),
            new Shift("CharredBeam", "CharredBeamGlow", 1f, false, "Night across the road from the drowned fire station, and the burnt house has caught again: the beams are glowing red in their cracks, and there is smoke under the water.", "Morning, and the burnt house across from the fire station is out again. They got it out."),
            new Shift("CowStall", "CowStallCow", 0.85f, false, "Dusk at the drowned dairy, and the herd has come in for milking: in nearly every stall in the byre there is a cow, pale as milk, chewing, her name on the board over her. Nobody fetched them.", "Morning at the drowned dairy, and the byre is empty again, the straw still warm."),
            new Shift("TumbleDryer", "TumbleDryerOn", 0.8f, false, "Night at the drowned launderette, and the dryers have started by themselves, the whole row of them lit and going round, somebody's washing tumbling in the warm.", null),
            new Shift("PhoneBox", "PhoneBoxLit", 1f, false, null, null),
            new Shift("AllotmentShed", "AllotmentShedLit", 0.35f, false, "Dusk on the drowned allotments, and here and there a lantern has been lit in a shed window: the fanciers are sitting up for the birds.", null),
            new Shift("Brazier", "BrazierLit", 1f, false, "Night in the drowned hall, and the braziers between the colonnades are alight, all of them, all at once, and every stone diver's shadow points down the hall towards the hole.", "Morning in the drowned hall, and the braziers are cold again, and laid."),
            new Shift("EmptyRope", "RopeLantern", 0.5f, false, "Night on the wishing floor, and lanterns are coming down on ropes out of the dark, here and there, turning slowly over the coins: people up there, looking for things they dropped.", "Morning on the wishing floor, and the lanterns have gone back up, every one, and whatever they were looking for is still down here."),
            new Shift("NurseryFire", "NurseryFireLit", 1f, false, "Night in the drowned nursery, and the fires have been banked up behind their guards, glowing, the way they were kept in all night. Nobody banked them.", "Morning in the drowned nursery, and the fires are down to ash again."),
            new Shift("HangingMirrorball", "HangingMirrorballLit", 1f, false, "Night at the drowned roller rink, and the mirrorball has started to turn, throwing spots of coloured light round and round the boards. Somewhere, very faintly, the organ.", "Morning at the drowned roller rink, and the mirrorball hangs dark and still again."),
            new Shift("ExhibitLamp", "ExhibitLampLit", 1f, false, "Night at the drowned aquarium, and the exhibit lamps have come on, shining down into the tanks for visitors after hours.", "Morning at the drowned aquarium, and the exhibit lamps are out."),
            new Shift("SodaFountain", "SodaFountainLit", 1f, false, "Night at the drowned ice-cream parlour, and the soda fountains are lit up from behind, every bottle, for the late crowd after the pictures.", "Morning at the drowned ice-cream parlour, and the soda fountains are dark."),
            new Shift("TarPot", "TarPotLit", 1f, false, "Night in the drowned boatyard, and fires have been lit under the tar pots, and the smell of hot tar goes all through the yard, for hulls nobody is caulking.", "Morning in the drowned boatyard, and the fires under the tar pots are out."),
            new Shift("FlashStand", "FlashStandLit", 1f, false, "Night in the drowned photographer's studio, and the flashes have started going off, white, again and again, for a sitting nobody booked. In each one, for an instant, there is somebody in the chair.", "Morning in the drowned photographer's studio, and the flashes have stopped."),
            new Shift("NaphthaFlare", "NaphthaFlareLit", 1f, false, "Night at the drowned menagerie, and the naphtha flares round the cages have caught, all of them, roaring yellow on their poles: the evening show. Something in the cages has come to the bars to see.", "Morning at the drowned menagerie, and the naphtha flares round the cages have burned out."),
            new Shift("PoolLamp", "PoolLampLit", 1f, false, "Night at the drowned lido, and the lamps round the pools have come on, every globe, and the pools of air are shining: a night swim, and nobody in the water.", "Morning at the drowned lido, and the lamps round the pools are out."),
            new Shift("Bunting", "BuntingLit", 1f, false, "Night at the drowned town hall, and lanterns have been lit all along the bunting, and somewhere, very faintly, there is a band, and cheering: the celebration nobody had.", "Morning at the drowned town hall, and the lanterns on the bunting are out, and the square is quiet."),
            new Shift("NewsDesk", "NewsDeskLit", 1f, false, "Night in the drowned printing works, and in the newsroom the green lamps are lit and the typewriters are going, all of them, the late edition coming in. Nobody is typing.", "Morning in the drowned printing works, and the newsroom is quiet, and the lamps are out."),
            new Shift("KneadingTrough", "KneadingTroughRisen", 1f, false, "Night in the drowned bakery, and in the bakehouse the dough in the troughs has begun to rise, up and over the lips, breathing, as if the bakers were coming in at three to knock it back.", "Morning in the drowned bakery, and the dough in the troughs has sunk back down."),
            new Shift("Forge", "ForgeLit", 1f, false, "Night in the drowned smithy, and the forges have caught, every one, the coals white at their hearts, and somewhere among them, very faintly, a hammer is ringing on an anvil.", "Morning in the drowned smithy, and the forges are out, and the hammer has stopped."),
            new Shift("Copper", "CopperLit", 1f, false, "Night in the drowned brewery, and the fires have been lit under the coppers, though nobody lit them, and the smell of malt is coming up through the water. Somewhere a mallet knocks a tap in.", "Morning in the drowned brewery, and the fires under the coppers are out, and the coppers are cold."),
            new Shift("RelayRack", "RelayRackLive", 1f, false, "Night in the drowned telephone exchange, and in the apparatus room the relays have begun to click, row after row, and their lamps to flicker: calls are going through. Nobody placed them.", "Morning in the drowned telephone exchange, and the relays have gone quiet."),
            new Shift("JackInTheBox", "JackInTheBoxSprung", 1f, false, "Night in the drowned toyshop, and all down the aisles the lids of the jack-in-the-boxes have flown open, one after another, and the jacks are nodding on their springs.", "Morning in the drowned toyshop, and the jacks have gone back into their boxes, and the lids are shut."),
            new Shift("BowlingSign", "BowlingSignLit", 1f, false, "Night in the drowned bowling alley, and the neon over the doors has buzzed on, pink and blue, and down the lanes, very faintly, pins are going down.", "Morning in the drowned bowling alley, and the neon over the doors has gone dark."),
            new Shift("FilmPoster", "FilmPosterLit", 1f, false, "Evening at the drowned cinema, and the lightboxes in the foyer have come on, every poster lit for a film nobody ever made. The late show is about to begin.", "Morning at the drowned cinema, and the posters in the foyer have gone dark."),
            new Shift("WritingDesk", "WritingDeskLit", 1f, false, "Night in the sea's post office, and the lamps on the writing desks have come on, one by one, and somewhere among them a pen is scratching. The letters are being answered.", "Morning in the sea's post office, and the lamps on the writing desks are out, and every letter on them is a little longer than it was."),
            new Shift("FloorStar", "FloorStarBright", 1f, false, "Night in the drowned observatory, and the points of light in the floor are coming up bright, all of them at once, the constellations standing out of the slate the way the stars do when the last of the light goes.", "Morning in the drowned observatory, and the lights in the floor have gone faint again."),
            new Shift("GhostLightDark", "GhostLight", 1f, false, "Night in the drowned theatre: the house has emptied, the footlights have gone down, and on the empty stage the ghost light has come on by itself, one bare bulb, for whoever performs there now.", "Morning in the drowned theatre, and the ghost light is out, and the creatures of the place are filing back in to take their seats."),
            new Shift("SteamVent", "ColdVent", 1f, false, "Night in the drowned bathhouse: the steam stops coming up through the gratings, all at once, and the pools go cold, and somewhere under the floor the pipes begin to knock.", "Morning in the drowned bathhouse, and the steam is coming up through the gratings again, and the pools are hot."),
            new Shift("Narrowboat", "NarrowboatLit", 1f, false, "Dusk on the drowned canal: lamplight in the portholes of the narrowboats, a lamp on every stern, supper laid in the cabins.", null),
            new Shift("HouseHearth", "HouseHearthLit", 0.6f, false, "Dusk in the drowned town, and there are fires in the hearths of the empty houses. Good fires, banked up. The chairs are pulled up close to them.", null),
            new Shift("GreatEgg", "GreatEggGlow", 1f, false, "Dusk in the drowned orchard, and the great eggs have begun to glow from inside. You can see the shapes in them now. One of them moved.", null),
            new Shift("SunkDinghy", "SunkDinghyLantern", 0.4f, false, "Dusk in the ship graveyard: lanterns have been lit in some of the sunk dinghies. Nobody is rowing them.", "Morning in the ship graveyard. The lanterns have gone out of the dinghies, and there are wet footprints in the silt that go nowhere."),
            new Shift("HorrorsCurtain", "HorrorsCurtainOpen", 1f, false, "Dusk in the drowned waxworks, and somebody has drawn back the black curtain over the chamber of horrors and tied it with its gold cords, as if for a private view.", null),
            new Shift("TarCopper", "TarCopperLit", 1f, false, "Night in the drowned ropewalk, and a fire has been lit under the tar copper. The tar is soft again and shining, and the smell of it goes all down the walk, as if there were yarns to tar in the morning.", "Morning in the drowned ropewalk. The fire under the tar copper is out, and the tar has gone hard again, with the mark of a yarn drawn through it."),
            new Shift("StormCone", "StormConeLit", 1f, false, "Night at the drowned weather station, and somebody has taken down the storm cone and hoisted the night signal in its place: three red lanterns up the mast, point down. Gale expected from the south.", "Morning at the drowned weather station. The lanterns are down and the cone is up again. The gale has not come."),
            new Shift("WardTable", "WardTableNight", 1f, false, "Night in the drowned hospital, and the flowers have been taken out of the wards, as they always were, and a lamp lit on every ward table for the night nurse. Her chair is pushed back from it. She will be back in a minute.", "Morning in the drowned hospital: the lamps are out on the ward tables and the flowers are back, fresh, in water that nobody changed."),
            new Shift("Firemouth", "FiremouthLit", 1f, false, "Night at the drowned pottery, and the fire mouths round the bottle kiln are glowing, every one, orange behind their grates, as if for a firing. Nobody is stoking them.", "Morning at the drowned pottery. The fire mouths have gone cold and black, and there is less coal by them than there was."),
            new Shift("CoatPegs", "CoatPegsEmpty", 1f, false, "Dusk in the drowned school, and the coats have gone from the pegs: every coat, every satchel, every cap, as if it were home time.", "Morning in the drowned school, and the coats are back on their pegs, every one, a little damp."),
            new Shift("ThreeBalls", "ThreeBallsLit", 1f, false, "Night in the drowned pawnshop's street, and a lantern has been lit over the three balls, and they are shining gold. The pawnshop is open late, the way pawnshops were on a Saturday night, for the ones who cannot come by day.", "Morning, and the lantern over the pawnshop has gone out, and the three balls have gone green again. Something on the shelves has been redeemed in the night: there is a gap, and a ticket torn in half."),     // round 61
            new Shift("BarberPole", "BarberPoleLit", 1f, false, "Dusk on the drowned high street, and the barber's pole has lit up inside its glass and begun to turn, though the motor is rusted solid. In the mirrors the shop goes on for ever, and every pole in every mirror is turning.", "Morning, and the barber's pole has stopped and gone dark. On the chair nearest the window a cape has been left folded, and there is hair on the floor that was not there last night."),     // round 64
            new Shift("UmbrellaStand", "UmbrellaStandEmpty", 1f, false, "Dusk, and the lost umbrellas have gone out of their stands, every one of them: it must be raining somewhere up there. Only the walking sticks are left, with their tags.", "Morning, and the umbrellas are back in their stands, every one of them wet, a puddle under each. The tags say where each was found. Some of the tags are new."),     // round 65
            new Shift("SewingMachine", "SewingMachineLit", 1f, false, "Night in the drowned tailor's, and the sewing machines have started up by themselves, every one under its little work lamp, the treadles rocking with nobody's feet on them.", "Morning, and the sewing machines have stopped. Beside each one a waistcoat is finished and folded, to measurements nobody gave. They are all the same size. It is your size."),     // round 66
            new Shift("Mannequin", "MannequinGone", 1f, false, "Night in the drowned department store, and the dummies have stepped down off their stands and gone walking in the aisles. You can hear them: small steps, close together, the way somebody walks in a long frock.", "Morning, and the dummies are back on their stands, every one of them turned to face the door. Each stands a little nearer to it than it did yesterday."),     // round 67
            new Shift("RetortBench", "RetortBenchLit", 1f, false, "Night in the drowned chemist's, and in the back room every spirit lamp on the retort bench has been lit, blue, and the glass has come to the boil. Something is being made up. The prescription is pinned to the shelf, and the name on it is yours.", "Morning, and the spirit lamps in the chemist's back room are out, the glass cold again. There is a little bottle on the counter, corked and labelled, waiting to be collected."),     // round 68
            new Shift("PlanetSun", "PlanetSunLit", 1f, false, null, null),     // round 70: the planetarium speaks through its LayerSays
            new Shift("StockPot", "StockPotBoiling", 1f, false, "Night in the drowned kitchen, and somebody nobody sees has stoked the fires under the stockpots until the bricks glow. They have come to a rolling boil. Supper, then. For whom?", "Morning, and the fires under the stockpots have sunk back to a glow, the broth turning slow and brown again. A clean bowl has been set out on the nearest table, and a spoon."),     // round 73
            new Shift("TankGlass", "TankGlassLit", 0.6f, false, "Night in the drowned aquarium, and the lamps have come on behind the tanks, the water lit green-blue. The fish are asleep against the glass with their eyes open. All of them are facing out.", "Morning, and the lamps behind the tanks have gone out. The fish are awake again and swimming, as if they had never been asleep, as if they had never been watching."),     // round 74
            new Shift("SunkDinghy", "SunkDinghyLit", 0.4f, false, "Night in the ship graveyard, and lanterns have been lit at the bows of the boats laid out in their rows, riding lights, the way boats show a light at anchor. As if the boats were only waiting for a tide.", "Morning, and the lanterns in the ship graveyard have been put out, every one, and taken in. The boats lie in their rows as before. One of them has been moved up a place."),     // round 75
            new Shift("GradingTable", "GradingTableLit", 1f, false, "Night in the egg orchard, and in the packing shed somebody is candling: an egg held on the lamp at every grading table, lit through, and something curled up in each. The trees outside creak, as if leaning in to see.", "Morning in the egg orchard, and the candling lamps are out. The eggs that were candled in the night have been put back in their trays, graded. One tray is labelled in pencil, in a hand you know: keep."),     // round 77
            new Shift("GearWheel", "GearWheelJewelled", 1f, false, "Night in the drowned clockworks, and the jewels in the great wheels have begun to glow, red as coals. Listen: the escapements have changed their beat. Everything is turning the other way, a tooth an hour, taking back the day.", "Morning in the drowned clockworks, and the jewels have gone dark again. The wheels turn forward, a tooth an hour, as if they never stopped. Your watch has lost a night. Nobody else's has."),     // round 78
            new Shift("ParaffinHeater", "ParaffinHeaterLit", 1f, false, "Night in the drowned greenhouse, and somebody has lit the paraffin heaters down the aisles to keep the frost off, though there is no frost down here and never was. The vines are leaning toward them.", "Morning in the drowned greenhouse, and the paraffin heaters are out, their wicks trimmed. The tomatoes have ripened in the night. They are warm to the touch."),     // round 79
            new Shift("GardenUrn", "GardenUrnBloom", 1f, false, "Night in the drowned garden, and the light from far above has gone out. The weed in the urns has stopped leaning and opened pale flowers, glowing faintly, all down the walks. It smells, for a moment, like a summer evening.", "Morning in the drowned garden, and the light comes back from far above. The flowers in the urns close and are only weed again, leaning all one way, towards the light."),     // round 80
            new Shift("UprightBell", "UprightBellLit", 0.3f, false, "Night in the field of bells, and here and there among them a lamp has been lit inside a bell, yellow behind its portholes. There are faces at the glass. None of them came up again.", "Morning in the field of bells, and the lamps inside them are out, the portholes dark again. Knock on any of them and the knock comes back from inside, as it always did."),     // round 81
            // (round 88) the reef feeds at night: the coral's polyps open, every knob a crown of tentacles held out into the
            // current, and they fluoresce (art_coralnight.py). Some heads stay shut.
            new Shift("CoralHead", "CoralHeadOpen", 0.7f, false,
                "Night on the blazing reef, and the coral is feeding: every polyp open, a little crown of tentacles held out into the current, and the reef glowing in specks of green and blue and gold.",
                "Morning on the reef: the polyps have drawn in, and the coral is only coral again."),
            // (round 89) the kelp cathedral at night: the sea otters asleep in the aisles, wrapped in fronds (art_kelpnight.py)
            new Shift("KelpTrunk", "KelpTrunkOtter", 0.25f, false,
                "Night in the kelp cathedral: the bars of light have gone, and in the aisles the sea otters are asleep on their backs, each wrapped in a frond so that it won't drift, paws over its eyes.",
                "Morning in the kelp: the light comes down in bars again, and the otters have unwrapped themselves and gone about their business."),
            // (round 90) the sponge cathedral at night: the lattice lit along its threads like glass fibre, the shrimp
            // that live inside seen against it (art_spongenight.py)
            new Shift("GlassSponge", "GlassSpongeLit", 0.85f, false,
                "Night in the sponge cathedral: the deep has lit its own small lights, and the glass sponges carry them up their threads the way glass fibre carries light, every lattice drawn in cold blue. In some you can see the shrimp that live inside.",
                "Morning in the sponge cathedral: the threads have gone dark, and the sponges are pale glass again, humming."),
            // (round 91) the aurora shelf at night: the crystals flare, violet and red at their tips (art_auroranight.py)
            new Shift("AuroraCrystal", "AuroraCrystalFlare", 0.6f, false,
                "Night on the aurora shelf, and the crystals are flaring: the green brighter than by day, and running up into violet and red at their tips, the colours the far north's sky shows at its strongest. The curtains on the floor are moving faster.",
                "Morning on the aurora shelf: the crystals have sunk back to their green, glowing and fading."),
            // (round 92) the tar pits and the lava gardens at night (art_tarlavanight.py): a will-o'-the-wisp over some of
            // the pools; the cracks in the black glass blazing
            new Shift("TarBones", "TarBonesWisp", 0.3f, false,
                "Night at the tar pits, and over some of the pools a light has come up: a will-o'-the-wisp, a little cold blue flame of marsh gas, hanging just above the bones. The old stories say it leads travellers into the bog. It is hanging over the ones it led.",
                "Morning at the tar pits: the wisps have gone out, and the pools are only black again."),
            new Shift("GlassShard", "GlassShardBlaze", 0.7f, false,
                "Night in the lava gardens, and the rock is deciding: the cracks in the black glass have opened and blaze yellow, and the seams at their feet have gone molten. The water over them boils harder.",
                "Morning in the lava gardens: the cracks have dulled to a glow again, and the glass has set a little harder."),
            // (round 93) the open eye and the ice grotto at night (art_eyeicenight.py): the lashes beaded with tears; the
            // lanternfish frozen in the ice, seen by their own light once no light comes through it
            new Shift("Lash", "LashWet", 1f, false,
                "Night on the open eye. It has not closed; it does not close. But it is watering now, every lash beaded with tears, and the floor around them glistens.",
                "Morning on the open eye: the tears have dried on the lashes. It is still looking at you."),
            new Shift("IcePillar", "IcePillarDark", 0.5f, false,
                "Night in the ice grotto: no light comes through the ice now, and in the dark you can see what is frozen in the pillars by its own light, lanternfish, caught in the ice with their lamps still lit.",
                "Morning in the ice grotto: the blue light comes through the ice again, and the fish in it are only shadows."),
            // (round 95) the bone choir and the drowned sky at night (art_choirkitenight.py): a candle lit on every stall as
            // for an evening service; a paper lantern lit on the kites' strings, the way night kites are flown
            new Shift("ChoirStall", "ChoirStallLit", 1f, false,
                "Evening in the bone choir, and a candle is lit on the arm of every stall, as for an evening service. Nobody was seen lighting them. The hum has found a second note, a little above the first.",
                "Morning in the bone choir: the candles are out, burnt no shorter, and the hum is one note again."),
            new Shift("LostKite", "LostKiteLantern", 1f, false,
                "Night on the drowned sky: the pale blue overhead has gone dark, and on the strings of the kites little paper lanterns have been lit, the way night kites are flown. Somebody up there is still flying them.",
                "Morning on the drowned sky: the blue is back overhead, and the lanterns on the kite strings have gone out."),
            new Shift("PubBar", "PubBarLit", 0.5f, false, null, null),                          // round 110: the towns' pubs, a lamp lit on the bar
            new Shift("ParlourGrate", "ParlourGrateLit", 0.6f, false, null, null),              // round 117: the towns' parlour fires lit at night
            new Shift("KitchenRange", "KitchenRangeLit", 0.6f, false, null, null),              // round 118: the ranges drawn up for supper
            new Shift("CookFire", "CookFireLit", 0.9f, false, null, null),                      // round 119: the showmen's fires burning up at night
            new Shift("WindowDisplay", "WindowDisplayLit", 0.8f, false, null, null),            // round 122: the pawnshop's window lit for a late customer
            new Shift("BusShelter", "BusShelterLit", 1f, false, null, null),                    // round 127: the bus shelters lit for the last bus
            new Shift("VacancyCard", "VacancyCardLit", 0.7f, false, null, null),               // round 141: the boarding houses' front-room lamps
            new Shift("PlaybillHoarding", "PlaybillHoardingLit", 1f, false, null, null),       // round 144: theatre-land's bills lit for the evening
            new Shift("MarketStall", "MarketStallLit", 0.8f, false, null, null),                // round 145: the night market's flares
            new Shift("IceCreamKiosk", "IceCreamKioskLit", 1f, false, null, null),             // round 146: the seaside illuminations
            new Shift("GiltWindow", "GiltWindowLit", 0.25f, false, null, null),                 // round 148: a clerk working late
            new Shift("WatchmansHut", "WatchmansHutLit", 1f, false, null, null),               // round 149: the watchman's fire
            new Shift("Scarecrow", "ScarecrowLantern", 0.6f, false, null, null),               // round 152: the turnip lanterns
            new Shift("Headstone", "HeadstoneCandle", 0.3f, false, null, null),                 // round 154: lights left on the graves
            new Shift("BoardedDoor", "BoardedDoorLit", 0.15f, false, null, null),              // round 159: somebody in the shut-up house
            new Shift("InnSign", "InnSignLit", 0.9f, false, null, null),                    // round 161: lit for the road
            new Shift("ShootingGallery", "ShootingGalleryLit", 1f, true, null, null),          // round 163: the fair, as its prize stalls
            new Shift("CandyFlossStall", "CandyFlossStallLit", 1f, true, null, null),
            new Shift("BrainCoral", "BrainCoralSpawning", 0.4f, false, null, null),              // round 165: the reef's brain corals spawn
            new Shift("FrozenTent", "FrozenTentLit", 1f, false, null, null),                  // round 168: a lamp in the ice grotto's tent
            new Shift("GlassFloats", "GlassFloatsLit", 0.5f, false,                         // round 173: a jelly in the bloom's floats
                "Night in the jellyfish bloom, and the jellies are lit all through the water, more of them than there are stars. Here and there one has drifted down into the net of a glass float and lights it from inside.",
                "Morning in the bloom: the jellies have dimmed, and the floats on the silt are only glass again."),
            new Shift("WishCairn", "WishCairnLit", 0.5f, false, null, null),                   // round 200: candles at the fallen stars
            new Shift("HuntersBlind", "HuntersBlindLit", 0.5f, false, null, null),             // round 200: waiting on the leviathan's road
            new Shift("ListeningTrumpet", "ListeningTrumpetLit", 1f, false, null, null),       // round 200: sitting up with the heart
            new Shift("ChiselRack", "ChiselRackLit", 1f, false, null, null),                 // round 204: digging on by lamplight
            new Shift("PlantedPennant", "PlantedPennantLit", 0.5f, false, null, null),         // round 204: a light to come back to
            new Shift("ToothTackle", "ToothTackleLit", 1f, false, null, null),               // round 204: in the black maw
            new Shift("KneelingMat", "KneelingMatLit", 0.6f, false, null, null),             // round 204: on the mirror floor
            new Shift("SoundingReel", "SoundingReelLit", 0.6f, false, null, null),           // round 205: a light let down the line
            new Shift("LensGrinder", "LensGrinderLit", 1f, false, null, null),               // round 205: grinding on in the prism caves
            new Shift("ShuckingBench", "ShuckingBenchLit", 1f, false, null, null),           // round 205: opening oysters by lamplight
            new Shift("VotiveOffering", "VotiveOfferingLit", 0.7f, false, null, null),       // round 206: candles in the sponge chapels
            new Shift("SalvageWinch", "SalvageWinchLit", 1f, false, null, null),             // round 206: the salvors' night tide
            new Shift("AmberBasket", "AmberBasketLit", 0.6f, false, null, null),            // round 207: the amber pickers' lantern
            new Shift("PitchBarrels", "PitchBarrelsLit", 1f, false, null, null),             // round 207: the pitch skimmers' lantern
            new Shift("SulphurBaskets", "SulphurBasketsLit", 0.6f, false, null, null),       // round 207: the sulphur miners' lamps
            new Shift("InkPots", "InkPotsLit", 0.6f, false, null, null),                     // round 207: the ink-catchers' candles
            new Shift("PickleCrocks", "PickleCrocksLit", 1f, false, null, null),             // round 208: the brine picklers' lantern
            new Shift("PaneRack", "PaneRackLit", 1f, false, null, null),                     // round 208: the glass cutters' lantern
            new Shift("DippedOar", "DippedOarLit", 0.6f, false, null, null),                 // round 208: a lantern in the boat above
            new Shift("VertebraLamp", "VertebraLampLit", 1f, false, null, null),             // round 209: the ambergris diggers' lamps
            new Shift("IceFishingHole", "IceFishingHoleLit", 0.7f, false, null, null),       // round 210: the ice fishers' lanterns
            new Shift("EggBasket", "EggBasketLit", 1f, false, null, null),                   // round 211: the vent cooks' lanterns
            new Shift("Nightstand", "NightstandLit", 0.5f, false, null, null),               // round 214: bedside lamps left on
            new Shift("LedgerDesk", "LedgerDeskLit", 0.5f, false, null, null),               // round 214: clerks working late
            new Shift("RopeStake", "RopeStakeLit", 0.25f, false, null, null),                // round 215: lanterns down the ropewalk
            new Shift("SackHoist", "SackHoistLit", 0.6f, false, null, null),                 // round 215: a lamp lit on the floor above
            new Shift("WardScreen", "WardScreenLit", 0.5f, false, null, null),               // round 216: the night nurses sitting up
            new Shift("TeachersDesk", "TeachersDeskLit", 0.3f, false, null, null),           // round 216: marking late
            new Shift("KeepersDesk", "KeepersDeskLit", 1f, false, null, null),               // round 217: the keeper's reading lamp
            new Shift("CinemaPaybox", "CinemaPayboxLit", 1f, false, null, null),             // round 217: open for the late showing
            new Shift("KickWheel", "KickWheelLit", 0.4f, false, null, null),                 // round 218: a potter throwing late
            new Shift("HoneyExtractor", "HoneyExtractorLit", 1f, false, null, null),         // round 218: spinning the honey out after dark
            new Shift("PitchKettle", "PitchKettleLit", 1f, false, null, null),               // round 220: the skimmers build the fire up for the night
            new Shift("BalloonBasket", "BalloonBasketLit", 1f, false, null, null),           // round 221: the balloonist's lantern
            new Shift("RobeBench", "RobeBenchLit", 0.6f, false, null, null),                 // round 222: bathing by lantern
            new Shift("SurveyStake", "SurveyStakeLit", 0.7f, false, null, null),             // round 230: the surveyors' lanterns down the line
            new Shift("SaltCart", "SaltCartLit", 1f, false, null, null),                     // round 236: a lamp on the miners' cart
            new Shift("SampleCase", "SampleCaseLit", 1f, false, null, null),                 // round 236: a candle in the walkers' case
            new Shift("SaltRakings", "SaltRakingsLit", 0.6f, false, null, null),             // round 237: a lantern on the rakers' heap
            new Shift("TrailingNet", "TrailingNetLit", 0.7f, false, null, null),             // round 237: comb jellies in the net
            new Shift("LeechJar", "LeechJarLit", 0.7f, false, null, null),                   // round 237: a candle on the leech jar
            new Shift("SieveCradle", "SieveCradleLit", 0.7f, false, null, null),             // round 241: a lantern on the amber washers' cradle
            new Shift("PlasterJackets", "PlasterJacketsLit", 0.6f, false, null, null),       // round 241: a candle on the jackets
            new Shift("HaulingSledge", "HaulingSledgeLit", 1f, false, null, null),           // round 241: a lantern on the star-haulers' sledge
            new Shift("SwallowedSkiff", "SwallowedSkiffLit", 0.7f, false, null, null),       // round 245: a lantern in the bitten skiff
            new Shift("SeedTrays", "SeedTraysLit", 0.6f, false, null, null),                 // round 245: a lantern on the pearl farmers' trays
            new Shift("ChainedHook", "ChainedHookLit", 0.6f, false, null, null),             // round 245: a lantern on the great hook for a lure
            new Shift("PackedLenses", "PackedLensesLit", 0.7f, false, null, null),           // round 249: a candle on the crate of lenses
            new Shift("Bathysphere", "BathysphereLit", 0.6f, false, null, null),             // round 249: a light inside the bathysphere
            new Shift("EmptyPlinth", "EmptyPlinthLit", 0.4f, false, null, null),             // round 249: a candle left on the empty plinth
            new Shift("SnaggedAnchor", "SnaggedAnchorLit", 0.6f, false, null, null),          // round 251: a lantern hung off the anchor's stock
            new Shift("WrackHeap", "WrackHeapLit", 0.6f, false, null, null),                  // round 251: a gatherer's lantern stood on the wrack
            new Shift("KrakenHoard", "KrakenHoardLit", 0.7f, false, null, null),              // round 251: a candle left in the kraken's hoard
            new Shift("HornRecorder", "HornRecorderLit", 0.6f, false, null, null),            // round 255: a candle on the horn recorder's cabinet
            new Shift("HourBell", "HourBellLit", 0.6f, false, null, null),                    // round 255: a lantern hung by the hour bell
            new Shift("SpireStump", "SpireStumpLit", 0.7f, false, null, null),                // round 255: a candle on the sawn spire stump
            new Shift("SulphurBarrow", "SulphurBarrowLit", 0.5f, false, null, null),          // round 259: a lantern left by a miners' barrow
            new Shift("Waymark", "WaymarkLit", 0.6f, false, null, null),                      // round 259: a light at a waymark, so the line can be walked
            new Shift("TrawlDoor", "TrawlDoorLit", 0.6f, false, null, null),                  // round 259: a diver's lamp left on the trawl door
            new Shift("TinHearts", "TinHeartsLit", 0.6f, false, null, null),                  // round 263: a candle lit among the pilgrims' tin hearts
            new Shift("TowelStack", "TowelStackLit", 0.5f, false, null, null),                // round 263: a lamp set on the towel shelves
            new Shift("PitchedSnag", "PitchedSnagLit", 0.4f, false, null, null),              // round 263: a skimmer's lantern hung in a snag
            new Shift("ProspectHole", "ProspectHoleLit", 0.6f, false, null, null),              // round 267: a prospector's lantern on the spoil
            new Shift("ChannelBuoy", "ChannelBuoyLit", 0.7f, false, null, null),                // round 267: a buoy's lamp lit
            new Shift("HareMortar", "HareMortarLit", 0.6f, false, null, null),                  // round 267: a candle stood by the hare's mortar
            new Shift("SmokeRack", "SmokeRackLit", 0.6f, false, null, null),                    // round 271: a cook's lantern hung on a smoking rack
            new Shift("FallenWindlass", "FallenWindlassLit", 0.6f, false, null, null),          // round 271: a lantern let down beside a fallen windlass
            new Shift("DiveStone", "DiveStoneLit", 0.5f, false, null, null),                    // round 271: a diving lamp left burning on a diver's stone
            new Shift("SulphurCakes", "SulphurCakesLit", 0.5f, false, null, null),              // round 275: a miner's lamp on a drying board
            new Shift("ShoreGleanings", "ShoreGleaningsLit", 0.5f, false, null, null),          // round 275: a keeper's lantern set on the gleanings
            new Shift("MiredCart", "MiredCartLit", 0.5f, false, null, null),                    // round 275: a lantern hung on a mired cart
            new Shift("SleepingRoll", "SleepingRollLit", 0.5f, false, null, null),              // round 279: a candle burning by a pilgrim's sleeping roll
            new Shift("CrockFloat", "CrockFloatLit", 0.6f, false, null, null),                  // round 279: a pickler's lamp on a crock float
            new Shift("DroppedKeepsakes", "DroppedKeepsakesLit", 0.5f, false, null, null),      // round 279: a candle left among the dropped keepsakes
            new Shift("TallyStone", "TallyStoneLit", 0.6f, false, null, null),                  // round 283: a watcher's lamp at the foot of a tally stone
            new Shift("BathingSteps", "BathingStepsLit", 0.5f, false, null, null),              // round 283: a lantern on the bathers' top step
            new Shift("HydrateMound", "HydrateMoundLit", 0.4f, false, null, null),              // round 283: a piece of the burning ice set alight
            new Shift("MirrorSlabs", "MirrorSlabsLit", 0.5f, false, null, null),                // round 287: a cutter's lamp set by the mirror slabs
            new Shift("HungAnchor", "HungAnchorLit", 0.6f, false, null, null),                  // round 287: a ship's riding light let down its anchor chain
            new Shift("RagCart", "RagCartLit", 0.5f, false, null, null),                        // round 287: a lantern hung on the rag-and-bone cart
            new Shift("RhubarbPots", "RhubarbPotsLit", 0.6f, false, null, null),                // round 291: a grower's candle among the forcing pots
            new Shift("PackingCases", "PackingCasesLit", 0.4f, false, null, null),              // round 291: a watchman's lantern on the packing cases
            new Shift("SkimmingRaft", "SkimmingRaftLit", 0.5f, false, null, null),              // round 291: a skimmer's lantern on a raft out on the tar
            new Shift("LavaTree", "LavaTreeLit", 0.5f, false, null, null),                      // round 295: the moulds' heartwood smouldering in the hollow
            new Shift("PeggedHide", "PeggedHideLit", 0.5f, false, null, null),                  // round 295: a tanner's lantern by the pegged hides
            new Shift("GooseBarnacles", "GooseBarnaclesLit", 0.5f, false, null, null),          // round 295: a gatherer's lantern by the goose barnacles
            new Shift("MoonThorn", "MoonThornLit", 0.4f, false, null, null),                    // round 299: the thorn-cutter's lantern hung in the moon thorn
            new Shift("CloudberryPatch", "CloudberryPatchLit", 0.4f, false, null, null),        // round 299: a picker's lantern among the cloudberries
            new Shift("WatchersSledge", "WatchersSledgeLit", 0.5f, false, null, null),          // round 299: a lantern hung on the watchers' sledge's prow
            new Shift("WellFern", "WellFernLit", 0.4f, false, null, null),                      // round 303: a wisher's candle among the well ferns
            new Shift("StarJelly", "StarJellyLit", 0.4f, false, null, null),                    // round 303: a star-watcher's lantern by the star jelly
            new Shift("EiderNest", "EiderNestLit", 0.4f, false, null, null),                    // round 303: a down-gatherer's lantern by the eider nests
            new Shift("Glasswort", "GlasswortLit", 0.4f, false, null, null),                    // round 307: a samphire-picker's lantern by the glasswort
            new Shift("SeaBeans", "SeaBeansLit", 0.4f, false, null, null),                      // round 307: a beachcomber's lantern by the sea beans
            new Shift("TarRushes", "TarRushesLit", 0.4f, false, null, null),                    // round 307: a tar-gatherer's rushlight among the rushes
            new Shift("Heartsease", "HeartseaseLit", 0.4f, false, null, null),                  // round 311: a pilgrim's candle by the heartsease
            new Shift("SteamMoss", "SteamMossLit", 0.4f, false, null, null),                    // round 311: a sulphur miner's lantern by the steam moss
            new Shift("Honesty", "HonestyLit", 0.4f, false, null, null),                        // round 311: a lantern shining through the honesty's pods
            new Shift("TarBlisters", "TarBlistersLit", 0.35f, false, null, null),               // round 315: a gas flame burning out of a lanced tar blister
            new Shift("Baleen", "BaleenLit", 0.4f, false, null, null),                          // round 315: a whalebone picker's lantern by the baleen
            new Shift("MannaLichen", "MannaLichenLit", 0.4f, false, null, null),                // round 315: a gleaner's lantern by the manna lichen
            new Shift("BuriedSupper", "BuriedSupperLit", 0.5f, false, null, null),              // round 319: the cook come back to the buried supper with a lantern
            new Shift("PumiceRaft", "PumiceRaftLit", 0.4f, false, null, null),                  // round 319: a night fisher's lamp set adrift on the pumice raft
            new Shift("PenShells", "PenShellsLit", 0.4f, false, null, null),                    // round 319: a silk gatherer's lantern by the pen shells
            new Shift("Silverweed", "SilverweedLit", 0.4f, false, null, null),                  // round 323: a root-digger's lantern by the silverweed
            new Shift("Cottongrass", "CottongrassLit", 0.45f, false, null, null),               // round 323: a watcher's stone lamp burning its wicks by the cottongrass
            new Shift("GlassHair", "GlassHairLit", 0.4f, false, null, null),                    // round 323: a gatherer's lantern by the glass hair
            new Shift("SquidEggMops", "SquidEggMopsLit", 0.5f, false, null, null),              // round 327: the young in the squid eggs making their own light
            new Shift("TearSalt", "TearSaltLit", 0.4f, false, null, null),                      // round 327: a mourner's candle in the crease by the tear salt
            new Shift("PillowLava", "PillowLavaLit", 0.4f, false, null, null),                  // round 327: a stone-cutter's lantern by the pillow lava
            new Shift("FrostFlorets", "FrostFloretsLit", 0.4f, false, null, null),              // round 331: an ice fisher's lantern set down in the frost flowers
            new Shift("ConchShells", "ConchShellsLit", 0.4f, false, null, null),                // round 331: a conch shell made a lamp, oil in its mouth and a wick lit
            new Shift("Dendrites", "DendritesLit", 0.4f, false, null, null),                    // round 331: a collector's lantern by the dendrite flakes
            new Shift("Travertine", "TravertineLit", 0.4f, false, null, null),                  // round 335: the bathers' candles on the travertine terraces
            new Shift("WarningStake", "WarningStakeLit", 0.5f, false, null, null),              // round 335: the warning stakes' pitch rags lit at dusk
            new Shift("Knitbone", "KnitboneLit", 0.3f, false, null, null),                      // round 335: a gatherer's lantern by the knitbone
            new Shift("HopperSalt", "HopperSaltLit", 0.4f, false, null, null),                  // round 339: lamps floated out in the hollows of the hopper salt
            new Shift("Moonwort", "MoonwortLit", 0.5f, false, null, null),                      // round 339: moonwort spikes giving back the light
            new Shift("Thunderbolts", "ThunderboltsLit", 0.3f, false, null, null),              // round 339: a collector's lamp left on the scree
            new Shift("BittenOars", "BittenOarsLit", 0.3f, false, null, null),                  // round 343: a boat lantern left by those looking for their own oars
            new Shift("SaltStalagmites", "SaltStalagmitesLit", 0.4f, false, null, null),        // round 343: miners' candle stubs left at the foot of the cones
            new Shift("AmberPineStump", "AmberPineStumpLit", 0.3f, false, null, null),          // round 343: a candle on the stump, the amber beads shining back
            new Shift("DriveInCar", "DriveInCarLit", 0.4f, false, null, null),                  // round 347: a car at the drive-in with its headlamps on
            new Shift("LobsterPots", "LobsterPotsLit", 0.3f, false, null, null),                // round 347: a lantern on the float that marks the string
            new Shift("WindingKey", "WindingKeyLit", 0.5f, false, null, null),                  // round 347: a lantern left hung on the winding crank
            new Shift("PicnicRug", "PicnicRugLit", 0.35f, false, null, null),                   // round 351: a picnic with a lantern on the rug
            new Shift("SaltCairn", "SaltCairnLit", 0.5f, false, null, null),                    // round 351: a storm lantern hung on a salt cairn
            new Shift("SpeakerPost", "SpeakerPostLit", 0.6f, false, null, null),                // round 351: a speaker post with its lamp lit
            new Shift("CandleHeart", "CandleHeartLit", 0.6f, false, null, null),                // round 355: a candle heart with every stub alight
            new Shift("BadAirBoard", "BadAirBoardLit", 0.4f, false, null, null),                // round 355: a red lantern hung on a bad air board
            new Shift("LawnBowls", "LawnBowlsLit", 0.3f, false, null, null),                    // round 355: a lantern set down at the end of the bowls rink
            new Shift("SoundingPlate", "SoundingPlateLit", 0.35f, false, null, null),           // round 359: a listener's lamp set down by a sounding plate
            new Shift("ClootieThorn", "ClootieThornLit", 0.35f, false, null, null),             // round 359: jam-jar lights hung in a clootie thorn
            new Shift("ThistledownDrift", "ThistledownDriftLit", 0.4f, false, null, null),      // round 359: fireflies settled in a thistledown drift
            new Shift("SeaPigHerd", "SeaPigHerdLit", 0.4f, false, null, null),                  // round 363: the sea pigs lit from within
            new Shift("BrittleStarBed", "BrittleStarBedLit", 0.4f, false, null, null),          // round 363: brittle stars flashing blue-green
            new Shift("FrozenBubbles", "FrozenBubblesLit", 0.35f, false, null, null),           // round 363: a pocket of the trapped gas let out and lit
            new Shift("BeadHalo", "BeadHaloLit", 0.35f, false, null, null),                     // round 367: a bead-picker's lamp set down by a vent
            new Shift("SaltPolygon", "SaltPolygonLit", 0.35f, false, null, null),               // round 367: a salt lamp burning on the salt polygons
            new Shift("BacterialMat", "BacterialMatLit", 0.4f, false, null, null),              // round 367: the bacterial mats glowing blue-green
            new Shift("TarTracks", "TarTracksLit", 0.35f, false, null, null),                   // round 371: a skimmer's lantern set down by the night's tracks
            new Shift("RainRings", "RainRingsLit", 0.4f, false, null, null),                    // round 371: the rain rings glowing with sea-light
            new Shift("SulphurPool", "SulphurPoolLit", 0.4f, false, null, null),                // round 371: the sulphur pools burning blue
            new Shift("PolypBed", "PolypBedLit", 0.4f, false, null, null),                      // round 375: the polyp beds glowing pink
            new Shift("WatchersChart", "WatchersChartLit", 0.4f, false, null, null),            // round 375: the watchers' charts filled in with glowing silt
            new Shift("ShedSuckerRings", "ShedSuckerRingsLit", 0.35f, false, null, null),       // round 375: scavengers glowing at the shed sucker rings
            new Shift("SpiralTrails", "SpiralTrailsLit", 0.4f, false, null, null),              // round 379: the acorn worms' trails glowing green
            new Shift("ShatterCones", "ShatterConesLit", 0.4f, false, null, null),              // round 379: star-dust shining in the shatter cones' grooves
            new Shift("LavaRopes", "LavaRopesLit", 0.45f, false, null, null),                   // round 379: the lava ropes' folds red-hot in the dark
            new Shift("SulphurDruses", "SulphurDrusesLit", 0.4f, false, null, null),            // round 383: the druses' sulphur burning blue
            new Shift("SandCollars", "SandCollarsLit", 0.4f, false, null, null),                // round 383: sea fireflies at the sand collars' eggs
            new Shift("Quicksilver", "QuicksilverLit", 0.4f, false, null, null),                // round 383: the hole's light lying in every bead of quicksilver
            new Shift("GardenEels", "GardenEelsLit", 0.4f, false, null, null),                  // round 387: the plankton sparking round the swaying eels
            new Shift("AnchorIce", "AnchorIceLit", 0.4f, false, null, null),                    // round 387: the anchor ice lit from within
            new Shift("IceLightShaft", "IceLightShaftMoon", 1f, false, null, null),             // round 570: moonlight through the grotto's roof
            new Shift("LightSplinters", "GlowwormThreads", 1f, false, null, null),              // round 572: glow-worms in the glass forest's clearings
            new Shift("Xenophyophores", "XenophyophoresLit", 0.4f, false, null, null),          // round 387: the brittle stars out of the xenophyophores' holes
            new Shift("Oarweed", "OarweedLit", 0.4f, false, null, null),                        // round 391: sea fireflies sparking in the oarweed
            new Shift("RinkLeavings", "RinkLeavingsLit", 0.4f, false, null, null),              // round 391: the mirrorball's spots sliding over the rink's leavings
            new Shift("LaneStrays", "LaneStraysLit", 0.4f, false, null, null),                  // round 391: cosmic bowling: the strays glowing under the blacklights
            new Shift("MarqueeLetters", "MarqueeLettersLit", 0.4f, false, null, null),          // round 395: the bulbs left in the fallen letters come on
            new Shift("GlassSeedheads", "GlassSeedheadsLit", 0.4f, false, null, null),          // round 395: the light the flowers drank comes back in their seeds
            new Shift("MillMeadow", "MillMeadowLit", 0.4f, false, null, null),                  // round 395: glow-worms up the stems of the corn weeds
            new Shift("FilmReels", "FilmReelsLit", 0.4f, false, null, null),                    // round 399: the spilled film lit silver from behind, still being shown
            new Shift("FallenPanes", "FallenPanesLit", 0.4f, false, null, null),                // round 399: the fallen panes give back the garden's light
            new Shift("SunkBuoys", "SunkBuoysLit", 0.4f, false, null, null),                    // round 399: the weed on the buoys' chains lit green, and the caged lamps on
            new Shift("SunkHouses", "SunkHousesLit", 0.4f, false, null, null),                  // round 403: the larvaceans' houses glow blue-white
            new Shift("FrostFlowers", "FrostFlowersLit", 0.4f, false, null, null),              // round 403: the frost flowers lit green, their tips burning green and rose
            new Shift("ShedZooids", "ShedZooidsLit", 0.5f, false, null, null),                  // round 403: the fallen links pulse violet end to end
            new Shift("FallingBubbles", "FallingBubblesLit", 0.45f, false, null, null),         // round 407: the falling bubbles carry the plankton's light down with them
            new Shift("PulseRipples", "PulseRipplesLit", 0.45f, false, null, null),             // round 407: the pulse ripples glow red with each beat
            new Shift("BilgeSlick", "BilgeSlickLit", 0.4f, false, null, null),                  // round 407: the ships' lanterns are caught in the bilge slicks
            new Shift("BreathPores", "BreathPoresLit", 0.45f, false, null, null),               // round 411: the breath pores glow rose-red, as if a fire were far down
            new Shift("Craterlets", "CraterletsLit", 0.4f, false, null, null),                  // round 411: the craterlets' splashes catch the earthshine
            new Shift("SquidBeaks", "SquidBeaksLit", 0.4f, false, null, null),                  // round 411: the old ink under the kraken's spat beaks shines blue
            new Shift("AirSeep", "AirSeepLit", 0.45f, false, null, null),                       // round 415: the bubbles of the air seeps carry a green sparkle up
            new Shift("Capillaries", "CapillariesLit", 0.45f, false, null, null),               // round 415: the capillaries in the eye's white are lit red from within
            new Shift("ShrimpBloom", "ShrimpBloomLit", 0.4f, false, null, null),                // round 415: the brine shrimp bloom sparkles blue-white where they row
            new Shift("StressCracks", "StressCracksLit", 0.45f, false, null, null),             // round 419: the white in the slabs' cracks glows faint blue from inside the stone
            new Shift("SnailTrail", "SnailTrailLit", 0.45f, false, null, null),                 // round 419: the snail trails glow faint green over the weed
            new Shift("SiftedGrit", "SiftedGritLit", 0.4f, false, null, null),                  // round 419: the grit that sifts down is lit from the floor above
            new Shift("VentSnow", "VentSnowLit", 0.45f, false, null, null),                     // round 423: the vent snow's bacteria glow faint blue-green
            new Shift("CoinRipple", "CoinRippleLit", 0.45f, false, null, null),                 // round 423: the wishes on the coin ripples glow gold along the crests
            new Shift("VentShrimp", "VentShrimpLit", 0.4f, false, null, null),                  // round 423: the vent shrimps' back patches shine pale gold
            new Shift("SulphurFrost", "SulphurFrostLit", 0.45f, false, null, null),             // round 427: the sulphur frost burns blue along its fronds
            new Shift("IronSpherules", "IronSpherulesLit", 0.4f, false, null, null),            // round 427: the bright iron beads glow ember red
            new Shift("HumRings", "HumRingsLit", 0.45f, false, null, null),                     // round 427: the hum rings shimmer lilac with the night's hum
            new Shift("SeaFans", "SeaFansLit", 0.45f, false, null, null),                       // round 431: the sea fans' polyps glow green at their tips
            new Shift("Gossamer", "GossamerLit", 0.45f, false, null, null),                     // round 431: the dew on the gossamer shines silver-blue
            new Shift("SmallAmmonites", "SmallAmmonitesLit", 0.45f, false, null, null),         // round 431: the small ammonites flash their nacre's fire
            new Shift("SeaGlass", "SeaGlassLit", 0.45f, false, null, null),                     // round 435: the sea glass holds the mirror hall's faint light and glows
            new Shift("PeleTears", "PeleTearsLit", 0.45f, false, null, null),                   // round 435: Pele's tears show an ember-red core
            new Shift("SnotFlowers", "SnotFlowersLit", 0.45f, false, null, null),               // round 435: the bone worms' plumes glow coral-pink
            new Shift("SpiculeMats", "SpiculeMatsLit", 0.45f, false, null, null),               // round 439: the spicule drifts carry the faint light along them and shine cold blue at the ends
            new Shift("AshDrifts", "AshDriftsLit", 0.45f, false, null, null),                   // round 439: the cinders in the ash drifts are not all out, and glow
            new Shift("LawnDaisies", "LawnDaisiesLit", 0.45f, false, null, null),               // round 439: glow-worms climb the shut daisies and light up
            new Shift("SalpChains", "SalpChainsLit", 0.45f, false, null, null),                 // round 443: the salp chains light up barrel by barrel
            new Shift("FairyRings", "FairyRingsLit", 0.45f, false, null, null),                 // round 443: the fairy-ring mushrooms glow with foxfire
            new Shift("ClinkerHeaps", "ClinkerHeapsLit", 0.45f, false, null, null),             // round 443: the newest clinker is not cold yet, and glows red in its cracks
            new Shift("StingerSkeins", "StingerSkeinsLit", 0.45f, false, null, null),           // round 447: the stinger skeins light violet-blue wherever the current brushes them
            new Shift("WeddingBaskets", "WeddingBasketsLit", 0.45f, false, null, null),         // round 447: the wedding baskets carry a cold green light, and the pair inside glow pink
            new Shift("NacreChips", "NacreChipsLit", 0.45f, false, null, null),                 // round 447: sea-fireflies spill blue light that pools in the nacre chips
            new Shift("SealHoles", "SealHolesLit", 0.45f, false, null, null),                   // round 451: the sky's pale light comes down through the seal holes and lies in them, ice-blue
            new Shift("MedicineBottles", "MedicineBottlesLit", 0.45f, false, null, null),       // round 451: the bottles the night ward's radium paint was mixed in glow green in the grass
            new Shift("Buttercups", "ButtercupsLit", 0.45f, false, null, null),                 // round 451: glow-worms come up on the pasture's clover, tails lit yellow-green
            new Shift("BrazierAsh", "BrazierAshLit", 0.45f, false, null, null),                 // round 455: what falls out of the lit braziers still burns, ember-red in the ash
            new Shift("HallWreaths", "HallWreathsLit", 0.45f, false, null, null),               // round 455: whoever lays the wreaths sets candles in them after dark, lit
            new Shift("MarineSnow", "MarineSnowLit", 0.45f, false, null, null),                 // round 455: the marine snow sparkles blue-green where the small glowing things in it are stirred
            new Shift("SaltVotives", "SaltVotivesLit", 0.5f, false, null, null),                // round 459: the pilgrims' candle ends are lit after dark
            new Shift("LensShards", "LensShardsLit", 0.5f, false, null, null),                  // round 459: the floor's stars are brighter, and every shard of lens catches one
            new Shift("WindowLight", "WindowLightLit", 0.6f, false, null, null),                // round 459: the light under the floor burns stronger after dark, rose red
            new Shift("BrinicleWebs", "BrinicleWebsLit", 0.5f, false, null, null),              // round 463: the brine channels in the ice light up pale blue from inside
            new Shift("Portholes", "PortholesLit", 0.5f, false, null, null),                    // round 463: something living in the old glass lights it sea-green
            new Shift("StreamGlass", "StreamGlassLit", 0.5f, false, null, null),                // round 463: every pebble of stream glass lit from within in its own colour
            new Shift("CatchLights", "CatchLightsLit", 0.5f, false, null, null),                // round 467: the reflected window has a lamp lit behind it
            new Shift("Spangles", "SpanglesLit", 0.5f, false, null, null),                      // round 467: the spangles catch the naphtha flares, gold sparks in the sawdust
            new Shift("FrozenFish", "FrozenFishLit", 0.5f, false, null, null),                  // round 467: the frozen fish's belly lights are still on inside the ice
            new Shift("Hubcaps", "HubcapsLit", 0.5f, false, null, null),                        // round 471: the chrome catches the pump globes' glow along one side
            new Shift("PondMussels", "PondMusselsLit", 0.5f, false, null, null),                // round 471: the open mussels' nacre shines faint blue-pink
            new Shift("BeeFlowers", "BeeFlowersLit", 0.5f, false, null, null),                  // round 471: the flowers show their nectar guides, violet, as bees see them
            new Shift("CoalSpill", "CoalSpillLit", 0.5f, false, null, null),                    // round 475: a few lumps still alight, red in their cracks
            new Shift("Dandelions", "DandelionsLit", 0.5f, false, null, null),                  // round 475: the clocks shine silver-blue, like little moons
            new Shift("LimeBracts", "LimeBractsLit", 0.5f, false, null, null),                  // round 475: glow-worms have climbed onto the bracts, green-gold
            new Shift("CrystalShards", "CrystalShardsLit", 0.5f, false, null, null),            // round 479: the shards give back the day's light, pale violet
            new Shift("RakedLeaves", "RakedLeavesLit", 0.5f, false, null, null),                // round 479: foxfire has taken in the heaps, a cold blue-green
            new Shift("WrackLine", "WrackLineLit", 0.5f, false, null, null),                    // round 479: sea-sparkle in the weed, blue specks
            new Shift("TasteBuds", "TasteBudsLit", 0.5f, false, null, null),                    // round 483: the papillae's pores glow rose, a wake of light
            new Shift("PickedSkeletons", "PickedSkeletonsLit", 0.5f, false, null, null),        // round 483: the bones phosphoresce, a cold green-white
            new Shift("NettleBeds", "NettleBedsLit", 0.5f, false, null, null),                  // round 483: glow-worms up the stems, yellow-green
            new Shift("ResinSeeps", "ResinSeepsLit", 0.5f, false, null, null),                  // round 485: the resin glows from inside, a coal under ash
            new Shift("AmberWindow", "AmberWindowWaking", 0.35f, false, null, null),           // round 544: the thing in the amber has moved, its eye lit
            new Shift("FernPrints", "FernPrintsLit", 0.5f, false, null, null),                  // round 485: foxfire in the old fronds, cold green
            new Shift("SplitGeodes", "SplitGeodesLit", 0.5f, false, null, null),                // round 485: the crystal hollows glow violet
            new Shift("PearlOfferings", "PearlOfferingsLit", 0.5f, false, null, null),          // round 488: every pearl a little moon, the rings drawn in light
            new Shift("OysterSpat", "OysterSpatLit", 0.5f, false, null, null),                  // round 488: the young shells glow sea green
            new Shift("DodgemScuffs", "DodgemScuffsLit", 0.5f, false, null, null),              // round 488: the spark-scorches still spit blue
            new Shift("MeltPools", "MeltPoolsLit", 0.5f, false, null, null),                    // round 492: the bands in the water burn on their own
            new Shift("ZodiacPavers", "ZodiacPaversLit", 0.5f, false, null, null),              // round 492: the brass signs come up in luminous star paint
            new Shift("ConfettiDrifts", "ConfettiDriftsLit", 0.5f, false, null, null),          // round 492: every fleck gives back a candy glow
            new Shift("GiantClams", "GiantClamsLit", 0.5f, false, null, null),                  // round 495: the mantles give back a blue light of their own
            new Shift("BlackCoralWhips", "BlackCoralWhipsLit", 0.5f, false, null, null),        // round 495: the polyps glow yellow-green along the stems
            new Shift("MeteoriteFragments", "MeteoriteFragmentsLit", 0.5f, false, null, null),  // round 495: the cut faces catch the star projector's light
            new Shift("Kneelers", "KneelersLit", 0.5f, false, null, null),                      // round 498: the gold thread catches the moon through the rose
            new Shift("CenserAsh", "CenserAshLit", 0.5f, false, null, null),                    // round 498: the resin grains glow red in the ash
            new Shift("CushionStars", "CushionStarsLit", 0.5f, false, null, null),              // round 498: the cream knobs glow a cold green
            new Shift("SinkRipples", "SinkRipplesLit", 0.5f, false, null, null),                // round 502: the rings hold a faint violet light
            new Shift("ScarTissue", "ScarTissueLit", 0.5f, false, null, null),                  // round 502: the new vessels in the scars glow red
            new Shift("JettyCreels", "JettyCreelsLit", 0.5f, false, null, null),                // round 502: a little lamp burns on the stack
            new Shift("LanternScales", "LanternScalesLit", 0.5f, false, null, null),            // round 505: the little blue lamps in the scales still burn
            new Shift("EndingTracks", "EndingTracksLit", 0.5f, false, null, null),              // round 505: the footprints hold a faint cold light where they stop
            new Shift("WatchersHides", "WatchersHidesLit", 0.5f, false, null, null),            // round 505: the green of the lights lies on the fur
            new Shift("FallenScoreboards", "FallenScoreboardsLit", 0.5f, false, null, null),    // round 509: the cracked screen flickers up green with the last game
            new Shift("SpongeSaplings", "SpongeSaplingsLit", 0.5f, false, null, null),          // round 509: the glass lattice carries the floor's glow up to the frill
            new Shift("PaleUrchins", "PaleUrchinsLit", 0.5f, false, null, null),                // round 509: a point of lilac light at every spine's tip
            new Shift("DrownedRoses", "DrownedRosesLit", 0.5f, false, null, null),              // round 513: the parterre's anemones glow rose-red after dark
            new Shift("EggFestoons", "EggFestoonsLit", 0.5f, false, null, null),                // round 513: the krakenlings in the egg strings light up
            new Shift("WildTussocks", "WildTussocksLit", 0.5f, false, null, null),              // round 513: sea-fireflies in the wild grass
            new Shift("Thistles", "ThistlesLit", 0.5f, false, null, null),                      // round 517: glow-worms light the thistle heads
            new Shift("SeaCabbages", "SeaCabbagesLit", 0.5f, false, null, null),                // round 517: glowing sea slugs graze the cabbages
            new Shift("Vertebrae", "VertebraeLit", 0.5f, false, null, null),                    // round 517: the old spines glow along the cord
            new Shift("HymnSheets", "HymnSheetsLit", 0.5f, false, null, null),                  // round 520: the hymn's notes light on the sheets
            new Shift("FallenChain", "FallenChainLit", 0.5f, false, null, null),                // round 520: hydroids light along the chain
            new Shift("DiverHelmets", "DiverHelmetsLit", 0.5f, false, null, null),              // round 520: a lanternfish lights the helmet's glass
            // the general ones last (round 45, 49): the first shift with pieces on a layer speaks for it at dusk and dawn
            new Shift("IronLamppost", "IronLamppostLit", 1f, false, "Dusk, and the lamps are coming on along the drowned streets, one after another, though nobody came round with the pole to light them.", null),
            new Shift("ReadingDesk", "ReadingDeskLit", 0.6f, false, "Night, and here and there the green lamps on the reading desks have come on, over books open at pages nobody turns.", "Morning, and the reading lamps are out."),
            new Shift("Gasolier", "GasolierLit", 1f, false, "Night, and the gasoliers have been lit, one after another, hissing softly over the counters, for customers who are not coming.", "Morning, and the gasoliers are out."),
        };

        static readonly Dictionary<int, int> toldDusk = new Dictionary<int, int>(), toldDawn = new Dictionary<int, int>();   // map -> day told

        // a layer's own words at dusk and dawn, over whichever piece's (round 45: a piece shared between layers, such as the
        // naphtha flare, would otherwise tell the fair that it is the menagerie)
        static readonly Dictionary<string, string[]> LayerSays = new Dictionary<string, string[]>
        {
            { "Fair", new[] { "Dusk at the drowned fair, and the naphtha flares have caught all down the midways, roaring yellow on their poles. The stalls are lit, and somewhere the organ has started on its three notes again.",
                              "Morning at the drowned fair. The flares are out, and the prizes on the stalls have been moved about in the night." } },
            // round 49: the ballroom shares the park's music stands, the canal the bakery's kneading troughs
            { "Ballroom", new[] { "Night in the drowned ballroom, and the little lamps have come on over the music stands on the band's dais, the music open at a waltz. The floor has been chalked for dancing. Nobody has come.",
                                  "Morning in the drowned ballroom: the lamps over the music stands are out, and there are scuff marks in the chalk on the floor that were not there last night." } },
            { "Planetarium", new[] { "Dusk at the drowned planetarium, and the lamps have come on down the planet walk, one by one, from the sun to the last planet, the way they did when there was an evening show.",
                                     "Morning at the drowned planetarium. The lamps along the planet walk are out, and one of the planets is on the other side of the path from where it was." } },
            // round 55: the mill and the apiary have the bakery's kneading trough in their houses
            { "Mill",     new[] { "Night at the drowned mill, and in the miller's house the dough has begun to rise in the trough, up and over the lip, as if somebody had set it to prove for the morning's bread. The wheel goes on turning.",
                                  "Morning at the drowned mill: the dough in the miller's trough has sunk back, and there is flour on the floor in the shape of a footprint." } },
            { "Apiary",   new[] { "Night at the drowned apiary, and in the beekeeper's cottage the dough has begun to rise in the trough, for bread to go with the honey. Out in the garden the hives are humming, very low.",
                                  "Morning at the drowned apiary: the dough in the cottage trough has sunk back, and one of the jars of honey on the bench has been opened." } },
            // (round 94) the twilight shelf has the sponge cathedral's glass sponges: its own words, not the cathedral's
            { "Twilight", new[] { "Night on the twilight shelf: the little blue light that reaches here has gone, and the glass sponges carry the deep's own lights up their threads instead, cold blue lattices standing in the dark.",
                                  "Morning on the twilight shelf: the blue comes back, what little of it reaches here, and the sponges are pale glass again." } },
            { "Canal",    new[] { "Dusk on the drowned canal: lamplight in the portholes of the narrowboats, a lamp on every stern, supper laid in the cabins.", null } },
        };

        public static void Tick(Map map)
        {
            try
            {
                CesspitDive cd = CesspitDive.Get;
                if (map == null || cd == null || cd.layer != map) return;
                bool night = PitBiomes.NightNow(), winter = PitBiomes.SeasonNow() == 3;
                string say = null;
                int owner = -1;             // the layer's own shift: the first in the list with words and any of its pieces here (round 49)
                bool any = false;
                for (int i = 0; i < Shifts.Length; i++)
                {
                    Shift s = Shifts[i];
                    ThingDef dd = DefDatabase<ThingDef>.GetNamedSilentFail(s.day), nd = DefDatabase<ThingDef>.GetNamedSilentFail(s.night);
                    if (dd == null || nd == null) continue;
                    if (owner < 0 && s.dusk != null && (map.listerThings.ThingsOfDef(dd).Count > 0 || map.listerThings.ThingsOfDef(nd).Count > 0)) owner = i;
                    bool lit = night && !(s.winterOff && winter);
                    List<Thing> from = map.listerThings.ThingsOfDef(lit ? dd : nd);
                    if (from.Count == 0) continue;
                    int changed = 0;
                    foreach (Thing t in new List<Thing>(from))
                    {
                        if (t.Destroyed || !t.Spawned) continue;
                        if (lit && s.share < 1f && Share(t.Position) >= s.share) continue;
                        if (!Rand.Chance(Step)) continue;
                        if (Swap(t, lit ? nd : dd, map)) changed++;
                    }
                    if (changed > 0) any = true;
                }
                // only the layer's own words, whichever of its pieces changed: a piece shared between layers (the lamp post,
                // the gasolier, the cab) must not tell the station it is the hotel
                if (!any || owner < 0) return;
                say = night && !(Shifts[owner].winterOff && winter) ? Shifts[owner].dusk : Shifts[owner].dawn;
                string[] own;
                if (LayerSays.TryGetValue(cd.biome, out own)) say = own[night ? 0 : 1];       // a layer's own words are final: null is silence
                if (say == null) return;
                int day = GenDate.DaysPassed;
                Dictionary<int, int> told = night ? toldDusk : toldDawn;
                int was;
                if (told.TryGetValue(map.uniqueID, out was) && was == day) return;
                told[map.uniqueID] = day;
                Messages.Message(say, MessageTypeDefOf.NeutralEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] night and day in the cesspit: " + e, 81240011); }
        }

        // the same things every night: a share by where the thing stands, not by its id (which changes with every swap)
        static float Share(IntVec3 c)
        {
            int h = Gen.HashCombineInt(c.x * 7349, c.z * 1931 + 17);
            return (float)((h & 0x7fffffff) % 1000) / 1000f;
        }

        static bool Swap(Thing t, ThingDef to, Map map)
        {
            IntVec3 c = t.Position;
            Rot4 rot = t.Rotation;
            float hp = t.def.useHitPoints && t.MaxHitPoints > 0 ? (float)t.HitPoints / t.MaxHitPoints : 1f;
            t.Destroy(DestroyMode.Vanish);
            Thing n = ThingMaker.MakeThing(to);
            if (n.def.useHitPoints) n.HitPoints = Mathf.Max(1, Mathf.RoundToInt(n.MaxHitPoints * hp));
            Plant was = t as Plant, now = n as Plant;
            if (was != null && now != null) now.Growth = was.Growth;          // (round 88) a plant twin keeps its size
            GenSpawn.Spawn(n, c, map, rot, WipeMode.VanishOrMoveAside);
            return true;
        }
    }
}
