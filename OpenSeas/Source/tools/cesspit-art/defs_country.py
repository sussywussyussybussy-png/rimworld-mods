# The country round the drowned places (round 3), into staged/files/Defs/CesspitCountry.xml:
#   python defs_country.py
import runpy, sys, os
ITEMS = [
    ("Hedgerow", "hedgerow", "A hawthorn hedge between drowned fields, thick and old, laid by hand a long time ago and grown out since. There is may blossom on it, white, in the dark, in every season. A wren's nest in it, empty.", 0.9, None, None, "(1.6,1.6)"),
    ("FieldGate", "field gate", "A five-bar gate into a drowned field, grey with weather, hung on its post and latched. It swings open at a push and closes again behind with a clack, as gates do, as if somebody were always just going through.", 0.25, "PassThroughOnly", None),
    ("Haystack", "haystack", "A round hay rick in a drowned meadow, thatched against a rain that never came and roped down with stones. The hay inside is still sweet. Somebody built it carefully, for a winter.", 0.9, None, None, "(2.6,2.6)", "(2,2)"),
    ("Scarecrow", "scarecrow", "A scarecrow in a drowned cornfield: an old coat on a cross of sticks, a turnip for a head under a hat. Its face has been drawn on with a burnt stick, and whoever drew it gave it a kind face.", 0.2, "PassThroughOnly", None, "(1.6,1.6)"),
    ("WillowTree", "willow", "A weeping willow on the bank, leaning out over water that is not there, its long fronds hanging to the silt and moving a little, all the time, in no wind.", 0.25, None, None, "(4.4,4.4)"),
    ("Reeds", "reeds", "A clump of reeds and bulrushes at the water's edge, dry and rattling, where there is no water any more. A moorhen's nest among them, with an egg in it, cold.", 0.1, "Standable", None, "(1.4,1.4)"),
    ("Milestone", "milestone", "A white-painted milestone by the lane, the miles cut into it and painted black: so many miles to a town whose name has worn off. Someone has been keeping the paint fresh.", 0.3, None, None, "(1.1,1.1)"),
    ("HayCart", "hay cart", "A farm wain heaped with hay, its shafts down on the ground where the horse was taken out of them, waiting in the yard to be unloaded. The horse never came back for it.", 0.8, None, None, "(2.6,2.6)", "(2,2)"),
    ("GorseBush", "gorse", "A gorse bush on the headland, dark and prickly and in yellow flower, as gorse always is. When gorse is out of blossom, the saying goes, kissing is out of fashion. It is always in blossom here.", 0.6, None, None, "(1.6,1.6)"),
    ("Cairn", "cairn", "A cairn on a top of the headland, a heap of grey stones, one added by everyone who ever came up here. The newest stone on it is still wet.", 0.6, None, None, "(1.4,1.4)"),
    ("Flagstaff", "flagstaff", "The weather station's white flagstaff, its yard and halyards, a storm signal still flying from it, red: gales expected. It has been flying for a long time.", 0.2, "PassThroughOnly", None, "(1.8,1.8)"),
    ("Privy", "privy", "The earth closet at the bottom of a ropemaker's garden, a heart cut in its door, a nail of torn newspaper inside, the dates on the newspaper all the same week.", 0.8, None, None),
]
LAYERS_TO_ZERO = []
sys.argv = ['make_feature_defs.py', os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'staged', 'files', 'Defs', 'CesspitCountry.xml')]
runpy.run_path(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'make_feature_defs.py'), init_globals={'ITEMS': ITEMS, 'LAYERS_TO_ZERO': LAYERS_TO_ZERO})
