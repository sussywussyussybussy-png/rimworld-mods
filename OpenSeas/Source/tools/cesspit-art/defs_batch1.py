# Batch 1 defs: the kitchen, the boatyard, the ice-cream parlour.
#   python defs_batch1.py "<...>/Source/staged/files/Defs/Cesspit.xml"
import runpy, os
ITEMS = [
    ("StockPot", "great stockpot", "A copper stockpot as big as a cottage, on a ring of fire bricks that are still warm, with a ladle you would need both arms to lift hooked over its rim. Something brown and slow turns in it. It has been reducing for a very long time.", 0.9, None, "(255,140,60,0)", "(3.4,3.4)", "(3,3)"),
    ("PantryShelf", "pantry shelves", "Floor-to-ceiling shelves of jars and crocks: pickled things, preserved things, things in brine that were in brine before the sea got to them. Every label is in the same careful hand, and the ink has run on all of them.", 0.6, None, None),
    ("Sink", "scullery sink", "A deep stone sink on two brick piers, its brass tap gone brown, a scrubbing brush laid ready on the edge. The plug is in. The sink is full, of course; so is everything.", 0.6, None, None),
    ("PrepTable", "cooks' table", "A long deal table scrubbed white down the middle by years of salt and sand, with a chopping board and a cleaver left on it, and three onions nobody got round to.", 0.5, None, None),
    ("PlateRack", "plate rack", "A wooden rack of white plates standing on edge to drain, two rows of them, enough for a dining room nobody can find. They chink against each other when the water moves.", 0.5, None, None),
    ("BoatFrame", "boat's frame", "A pair of sawn oak ribs standing up from the keel of a half-built boat, held to shape by a spall nailed across their tops. The next frame is chalked on the floor beside it, and was never cut.", 0.4, None, None),
    ("NameBoard", "board of boats' names", "A long blue board on the shed wall with boats' names painted down it in white: names for boats that were ordered and paid for and never launched. Some are crossed through. Most are not.", 0.3, None, None),
    ("TarPot", "tar pot", "A black iron pot of pitch on a little three-legged brazier, a brush stood in it. The pitch has gone hard on top, and is soft underneath, and warm, the way it was the morning the water came in.", 0.5, None, "(255,120,50,0)"),
    ("BlockRack", "ropes and blocks", "A rack of pegs along the wall with coils of new rope hung on them and wooden blocks on hooks between, sheaves greased, ready to be rove. Everything a boat needs to be hauled down a slip.", 0.4, None, None),
    ("TimberStack", "seasoning timber", "Oak planks stacked to season, sticks laid between every layer so the air could get round them. It got round them. So did the sea, which has seasoned them in its own way.", 0.7, None, None),
    ("SawHorse", "saw horses", "A pair of saw horses with a plank across them and the saw lying on it half way through the cut. The sawdust under them has never washed away.", 0.5, None, None),
    ("MarbleTable", "marble table", "A little round table of white marble on a twisted iron foot, with a glass dish on it and a long spoon. There is a pink scoop in the dish. It has not melted, and it is not going to.", 0.4, None, None),
    ("WireChair", "wire chair", "A little ice-cream-parlour chair, its back a wire heart, its red seat gone soft. It is pulled out from the table at an angle, as if somebody had just got up.", 0.3, None, None),
    ("SodaFountain", "soda fountain", "A block of marble with a row of brass taps gone green along its top and jars of syrup above them, every one a colour you could not name. Turn a tap and it gives a little sigh of bubbles, and nothing else.", 0.7, None, None),
    ("Booth", "booth", "A high-backed bench of buttoned red leather along the parlour wall, for courting couples and children who had been good. The buttons have rusted through and left brown stars on it.", 0.5, None, None),
    ("IceTubs", "freezer chest", "A white chest freezer in the back room with its lid propped open, and in the frost inside, row on row of tubs of ice cream waiting to go out front: colours nobody has a name for, all of them hard as the day they were made.", 0.6, None, None),
    ("Capstan", "capstan", "An iron capstan at the head of the slip, its bars still in their sockets and a turn of cable round its drum. Somebody walked round and round it to haul each boat up. The pawl clicks now and then, by itself, one notch.", 0.5, None, None),
    ("LaidUpBoat", "boat laid up", "A fishing boat hauled out on the hard for the winter, chocked up on blocks with shores along her sides, her paint half scraped. Her owner meant to come back for her in the spring.", 0.8, None, None, "(3.3,5.4)", "(3,5)"),
    ("JoinersBench", "joiner's bench", "A heavy bench in the joiners' shop with a wooden vice at one end, two planes laid on their sides as a good joiner leaves them, and a mallet. The shavings under it curl as if they were cut this morning.", 0.5, None, None),
    ("SparRack", "spars on trestles", "Long masts and yards laid across trestles to season, each one chalked with the name of the boat it was for. The chalk has stayed. Nobody knows how.", 0.5, None, None),
]
LAYERS_TO_ZERO = ["OS_CesspitLayer9_Kitchen", "OS_CesspitLayer9_Boatyard", "OS_CesspitLayer9_Parlour"]
runpy.run_path(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'make_feature_defs.py'), init_globals={'ITEMS': ITEMS, 'LAYERS_TO_ZERO': LAYERS_TO_ZERO})
