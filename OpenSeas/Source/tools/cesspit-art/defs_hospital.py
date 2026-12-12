# The drowned cottage hospital (round 6), into staged/files/Defs/CesspitHospital.xml:   python defs_hospital.py
import runpy, sys, os
H = os.path.dirname(os.path.abspath(__file__))
ITEMS = [
    ("OperatingTable", "operating table", "The operating table in the drowned hospital's theatre, white enamel on its column, the straps undone, a folded sheet at the foot. The last operation was a success, the surgeon wrote in the book. The patient is in Bed 4.", 0.6, None, None, "(1.4,1.4)"),
    ("TheatreLamp", "theatre lamp", "The great round lamp over the operating table, on its stand, still lit, a cold white light without a shadow in it. Fish come to it and hang there, very still, as if waiting to be seen.", 0.3, "PassThroughOnly", None),
    ("Wheelchair", "bath chair", "A cane-backed bath chair on big wheels, a tartan rug folded on the seat, left out on the path where a patient was taken for some air and then fetched in, in a hurry, and the chair forgotten.", 0.4, None, None),
    ("HospitalCot", "child's cot", "A small iron cot in the children's ward of the drowned hospital, high sides, a knitted blanket, a woollen rabbit with one ear chewed. The chart on the end says the child was much better and going home on the Monday.", 0.5, None, None),
    ("WardTable", "ward table", "A scrubbed table down the middle of a ward in the drowned hospital: a vase of flowers from somebody's garden, still fresh, a water jug and glasses, the afternoon post waiting to be given out.", 0.5, None, None, "(1.5,1.5)"),
    ("Ambulance", "motor ambulance", "The drowned hospital's motor ambulance in its shed, a square cream van with a red cross on its side and a brass bell on the bonnet. The back doors are shut. It was the last thing to come in that night, and nobody got out of it.", 0.8, None, None, "(5.2,5.2)", "(3,5)"),
    ("ChapelPew", "pew", "A plain oak pew in a little chapel, a hymn book left on it face down and a hassock on the floor in front, worn at one end, where somebody knelt a long time.", 0.5, None, None, "(1.05,1.05)"),
    ("ChapelAltar", "altar", "A small altar under a white cloth, a brass cross, two candles lit, a vase of lilies. The lilies are always fresh. Somebody keeps them so, and is never seen to.", 0.6, None, None),
    ("WashingLine", "washing line", "A washing line between two props, sheets pegged out on it, white and stirring, though they will never dry down here. Every sheet has the same laundry mark in the corner.", 0.2, "PassThroughOnly", None),
]
sys.argv = ['make_feature_defs.py', os.path.join(H, '..', '..', 'staged', 'files', 'Defs', 'CesspitHospital.xml')]
runpy.run_path(os.path.join(H, 'make_feature_defs.py'), init_globals={'ITEMS': ITEMS, 'LAYERS_TO_ZERO': []})
