# Batch H defs: set pieces for the natural places (the leviathan's road, the brine lake, the drowned sky, the
# upside-down sea). They go in a defs file of their own:
#   python defs_batchH.py "<...>/Source/staged/files/Defs/CesspitPlacesH.xml"
import runpy, os, sys
P = "PassThroughOnly"
ITEMS = [
    ("ShedScale", "shed scale", "A scale as broad as a door, shed on the road by whatever passes along it, horn-dark and ringed like a tree, with a sheen on it like oil on water. It is still warm on the side that lay against it.", 0.2, P, None),
    ("Vertebra", "great vertebra", "One bone of a backbone, a wheel of bone a diver could stand inside, with its wings and its spine still on it. The rest of the animal is further along the road, in pieces, and so is the next one.", 0.6, None, None),
    ("PickledSeal", "pickled seal", "A seal that strayed into the brine and lay down at its edge, and has lain there since, glossy and whole, its whiskers crusted with salt, its eyes shut. It does not smell of anything. It will not, ever.", 0.3, P, None),
    ("LostKite", "kite", "A paper kite, red and yellow, come down on the cloud-floor with its string still trailing up into the pale blue and its tail of paper bows lying in a curl. Somebody above was flying it, once, on a windy day.", 0.2, P, None),
    ("DippedOar", "oar", "An oar dipping down through the bright floor from a boat on the other side of it, its blade wet and dripping upwards, the ripples going out round it in rings. Now and then it moves, as if somebody up there were still rowing.", 0.3, P, None),
]
LAYERS_TO_ZERO = []      # (done at merge, in Cesspit.xml)
runpy.run_path(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'make_feature_defs.py'), init_globals={'ITEMS': ITEMS, 'LAYERS_TO_ZERO': LAYERS_TO_ZERO})
