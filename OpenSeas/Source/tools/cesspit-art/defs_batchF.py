# Batch F defs: the sponge cathedral, the salt cathedral, the bone choir, the drowned garden, the glass garden.
#   python defs_batchF.py "<...>/Source/staged/files/Defs/CesspitPlacesF.xml"
# (a defs file of its own; the layers' <features> counts in Cesspit.xml are changed at merge, not here)
import runpy, os, sys
P = "PassThroughOnly"
ITEMS = [
    ("FallenSponge", "toppled glass sponge", "A glass sponge that has come down, lying on its side in the silt like a lantern dropped in the street. Its lattice has cracked along one flank and the silica threads spill out of it, finer than hair. Water still goes through it, and it still hums, a little flatter than the others.", 0.4, None, None),
    ("SaltAltar", "salt altar", "A long altar cut out of the living salt, white veined with rose, its steps worn hollow by knees. A cloth was laid on it once and the salt has come up through the weave and kept it, every fold, stiff as stone. Nothing has been set on it for a very long time.", 0.9, None, "(255,200,200,0)", "(3.4,2.4)", "(3,2)"),
    ("ChoirStall", "bone choir stall", "A choir stall built of long bones fitted together without a nail, the seat worn smooth and the hymn rest in front of it still holding a page. Sit in it and the hum of the place comes up through the seat, very low, as if somebody beside you had started a note and was waiting for you to find it.", 0.35, P, None),
    ("BoneOrgan", "bone organ", "An organ whose pipes are bones, the long bones of things nobody has names for, ranked tallest in the middle, with a keyboard of teeth. Nobody plays it. The water goes in at the bottom of the pipes and out at the top, and that is the hum.", 0.9, None, None, "(5.4,3.2)", "(5,2)"),
    ("BoneLectern", "choirmaster's lectern", "A lectern of stacked vertebrae with a great book of music open on it and a baton of white bone laid across the page. The notes on the page are all the same note, written out over and over, as if the choir were learning it.", 0.5, None, None),
    ("Sundial", "drowned sundial", "A sundial on a stone pillar, its gnomon gone green, the hours worn off its face. The light down here comes from straight above and casts no shadow, so it tells the same time all day: none at all.", 0.5, None, None),
    ("GardenUrn", "garden urn", "A stone urn on a plinth at the corner of a walk, chipped at the rim. Somebody planted it with something bright once. The weed has it now, and spills over the sides in long soft strands that lean all one way, towards the light.", 0.5, None, None),
    ("Topiary", "overgrown topiary", "A clipped box peacock that nobody has clipped since the water came. It has grown out shaggy and dark, weed through it, but if you stand back you can still see the tail spread and the small proud head.", 0.6, None, None),
    ("GlassCloche", "glass cloche", "A bell jar set over one of the glass flowers as if it were tender and the frost might get it. The flower inside is lit and quite still. Outside the jar the others tinkle when the water moves; this one never does.", 0.4, None, "(230,210,255,0)"),
    ("GlassChimes", "glass chimes", "Long tubes of coloured glass hung from an iron crook, with a little light at the top. They ring when the water moves and go on ringing for a while after it stops, which is how you know something has just gone past.", 0.25, P, "(255,236,170,0)"),
]
LAYERS_TO_ZERO = []
runpy.run_path(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'make_feature_defs.py'), init_globals={'ITEMS': ITEMS, 'LAYERS_TO_ZERO': LAYERS_TO_ZERO})
