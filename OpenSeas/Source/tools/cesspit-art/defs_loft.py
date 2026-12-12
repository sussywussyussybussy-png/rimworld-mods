# The drowned pigeon lofts' allotments (round 11), into staged/files/Defs/CesspitLoft.xml:   python defs_loft.py
import runpy, sys, os
H = os.path.dirname(os.path.abspath(__file__))
ITEMS = [
    ("AllotmentShed", "allotment shed", "A shed on an allotment, painted the green the council painted everything, a felt roof, a window with a sack for a curtain, inside it a kettle on a primus, a deckchair and a tin of seed potatoes for next year.", 0.9, None, None, "(1.6,1.6)"),
    ("AllotmentShedLit", "allotment shed, lantern lit", "An allotment shed at night with a lantern lit in its window, the door open a crack and a fancier inside sitting up in the deckchair with his tea, waiting for the birds to come home. They might come in the night. You never know.", 0.9, None, "(255,214,130,0)", "(1.6,1.6)"),
    ("ColdFrame", "cold frame", "A low brick cold frame with its glass light propped open on a stick, seedlings in rows inside, lettuces and leeks and somebody's prize onions, pricked out the week before the water came. They have grown on, a little, every year.", 0.3, "PassThroughOnly", None),
    ("CabbageRow", "cabbages", "A row of cabbages on an allotment, blue-green and heavy, nibbled by slugs, one or two gone to seed and flowering yellow. Nobody will cut them now, and they will not stop growing.", 0.0, "Standable", None),
    ("RhubarbPots", "rhubarb", "Rhubarb under its terracotta forcing pots, the lids on, pink stalks pale and sweet growing in the dark underneath, and one plant left uncovered, its leaves as big as umbrellas.", 0.2, "PassThroughOnly", None),
    ("BasketingTable", "basketing table", "The table in the Homing Society hut where the birds were marked for the race: each ring put on and its number written in the book, the race basket packed, the clocks set and sealed together at the same moment. The last race basket on it is empty.", 0.5, None, None, "(1.5,1.5)"),
]
sys.argv = ['make_feature_defs.py', os.path.join(H, '..', '..', 'staged', 'files', 'Defs', 'CesspitLoft.xml')]
runpy.run_path(os.path.join(H, 'make_feature_defs.py'), init_globals={'ITEMS': ITEMS, 'LAYERS_TO_ZERO': []})
