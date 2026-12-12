# Batch E defs: the sunken city, the upturned aquarium, the egg orchard, the ship graveyard, the field of bells.
#   python defs_batchE.py "<...>/Source/staged/files/Defs/CesspitPlacesE.xml"
# The layers' own <features> counts are zeroed at merge (not here): OS_CesspitLayer2_City, OS_CesspitLayer9_Aquarium,
# OS_CesspitLayer9_Orchard, OS_CesspitLayer6_Graveyard, OS_CesspitLayer9_BellField.
import runpy, os
P = "PassThroughOnly"
ITEMS = [
    # the sunken city
    ("TownWell", "town well", "The well in the middle of the square, its ring of cut stones worn into dips where the buckets rested, a windlass over it under a little roof. The rope goes down into dark water, under the water. Nobody can say how a well under the sea has water in it that is not the sea, but it does, and it is sweet.", 0.9, None, None, "(3.4,3.4)", "(3,3)"),
    ("NamelessStatue", "nameless statue", "A statue on a plinth in a little square, of somebody in a long robe holding out one hand. The face has worn quite smooth, and so has the plinth where the name was cut: you can feel with your fingers where the letters were, and not one of them.", 0.7, None, None),
    ("BlankSignpost", "fingerpost", "A wooden fingerpost at a crossing, three arms pointing three ways down three streets. The names have weathered off all of them. The arms still point, very firmly, as if that were enough.", 0.3, None, None),
    ("HouseHearth", "cold hearth", "The hearth of a house in the sunken city, a stone chimney breast and a crane with a black kettle still on its hook. The ashes in the grate are the ashes of the last fire. Somebody swept round them first.", 0.7, None, None),
    # the upturned aquarium
    ("TankGlass", "tank glass", "A pane of the thick old glass that fronts a tank, green at the edges, held in a brass frame. On the outside, at about the height of a fish, the glass is clouded with nose-prints.", 0.9, None, None),
    ("TankLabel", "exhibit label", "A brass label screwed to the glass of a tank, three lines in a careful engraved hand, in no language anyone has. The fish stop in front of it and stay a while, as if reading.", 0.9, None, None),
    ("TankAir", "dry air", "The air inside a tank, held in behind the glass: dry, still, a little warm, with dust hanging in it in the lamplight. It has not been breathed by anybody for a very long time. Nothing in the sea can get in, and nothing in the tank has wanted to get out.", 0.05, None, None),
    ("ExhibitLamp", "standard lamp", "A standard lamp with a fringed shade, inside a tank, lit. Somebody keeps it lit. The bulb never goes, and there is no wire.", 0.3, None, "(255,220,150,0)"),
    ("ExhibitChair", "fireside chair", "An armchair in faded chintz with a crocheted cover on its back, set at an angle to a fire that is only painted on the wall. The seat is sunk in the shape of someone sitting there, and the fish look at the shape for a long time.", 0.5, None, None),
    ("ExhibitTable", "tea table", "A little round table with a lace cloth, inside a tank, laid for one: a cup and saucer, a plate with one biscuit on it. The tea in the cup is still faintly warm, through the glass.", 0.4, None, None),
    ("ExhibitBed", "iron bed", "A narrow iron bed inside a tank, made up tight with a patchwork quilt, the pillow plumped. It has never been slept in, or it has been made again every morning by somebody very careful.", 0.4, None, None),
    ("PaintedTown", "painted backdrop", "The back wall of a tank, painted: a little town with red roofs under green hills and a yellow sun, done by somebody who had only heard about towns. In the middle of it there is a little painted door with a brass knob, and the knob is real.", 0.9, None, None, "(3.2,1.6)", "(3,1)"),
    # the egg orchard
    ("EggSapling", "egg sapling", "A young egg tree in the nursery rows, a pale stem no thicker than a finger and a few twigs, each with an egg on it as small as a pea in a bead of jelly. Some of the peas are moving already.", 0.3, None, None),
    ("OrchardLadder", "orchard ladder", "A three-legged orchard ladder, the kind that stands on its own between the trees, left open under a branch. The top rung is worn pale and sticky with old jelly.", 0.3, None, None),
    ("EggCrate", "egg crates", "Wooden crates packed with straw and eggs, stacked ready to go out, the jelly dried to a shine on them. They were never sent. Now and then one of the crates shifts by itself.", 0.6, None, None),
    ("SpentShells", "spent shells", "A litter of broken shells and a skin of jelly gone slack on the silt, where a clutch fell and hatched. Whatever came out has gone. The shells are still warm.", 0.1, P, None),
    ("GreatEgg", "great egg", "An egg as big as a diver, lying in its own skin of jelly in the nest-mound, warm to the hand. There is something curled up dark inside, and if you keep your hand there long enough it turns over.", 0.8, None, None, "(2.4,2.4)", "(2,2)"),
    # the ship graveyard
    ("Figurehead", "figurehead", "The figurehead of a ship that went down the cesspit, lying on her back in the silt where the bow broke off: a carved woman with her arms crossed and her paint coming away in flakes, weed in her wooden hair. She is looking up, the way she always looked ahead.", 0.6, None, None),
    ("ShipsWheel", "ship's wheel", "A ship's wheel sunk half into the silt, its spokes standing up out of it. Give it a turn and it turns, and somewhere off among the wrecks something groans and shifts.", 0.5, None, None),
    ("Rudder", "rudder", "A rudder torn off its sternpost, lying flat, its iron pintles rusted to stumps. It steered something all the way down here.", 0.5, None, None),
    ("ChainHeap", "heap of anchor chain", "Anchor chain in a heap, every link as long as an arm, rusted into one great lump. Somebody paid it all out, link after link, and it never found a bottom until it found this one.", 0.7, None, None),
    ("SunkDinghy", "sunk rowing boat", "A rowing boat lying in its row with the others, planked and patched, half full of silt, one oar still shipped. They have been laid out side by side as if somebody had come down and put them in order.", 0.7, None, None, "(2.4,4.4)", "(2,4)"),
    ("HullRibs", "boat's ribs", "The ribs of a boat standing up out of the silt like the ribs of an animal, the planks long gone from them and weed growing up through. The keel between them still runs straight.", 0.5, None, None),
    # the field of bells
    ("UprightBell", "standing diving bell", "A brass diving bell standing upright on its rim on the silt, its chain going straight up taut into the black, as if whatever was holding it up there were still holding. The portholes are dark. Knock on it and the knock comes back from inside.", 0.8, None, None),
    ("ChainDown", "chain from above", "A chain hanging down out of the black, and the slack of it heaped on the silt where it ends. Pull on it and it is fast to something, a very long way up.", 0.2, P, None),
    ("Bathysphere", "bathysphere", "A steel ball with three thick portholes and a round hatch, bolted shut from the inside, sunk to its middle in a crater of thrown-up silt. Its cable goes up into the dark, cut or not cut. The glass of the portholes is fogged on the inside.", 0.9, None, None, "(2.6,2.6)", "(2,2)"),
    ("BallastWeights", "ballast weights", "Cast-iron ballast weights in a row, slipped off a bell's skirt. They were meant to be dropped to come up again. Somebody dropped them, and did not come up.", 0.4, None, None),
    ("AirHose", "air hose", "Red rubber air hose lying in loose coils on the silt, a brass coupling at its end with nothing on it. A breath of old air comes out of it now and then, from somewhere up the line.", 0.1, P, None),
]
LAYERS_TO_ZERO = []
runpy.run_path(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'make_feature_defs.py'), init_globals={'ITEMS': ITEMS, 'LAYERS_TO_ZERO': LAYERS_TO_ZERO})
