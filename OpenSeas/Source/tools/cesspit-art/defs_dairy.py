# The drowned dairy farm (round 9), into staged/files/Defs/CesspitDairy.xml:   python defs_dairy.py
import runpy, sys, os
H = os.path.dirname(os.path.abspath(__file__))
ITEMS = [
    ("CowStall", "cow stall", "A stall in the byre of the drowned dairy, clean straw down, the chain hanging loose, the cow's name chalked on the board over the manger. The stall is empty by day. The straw is warm.", 0.3, "PassThroughOnly", None),
    ("CowStallCow", "cow stall, a cow in it", "A stall in the byre at night, and the cow whose name is on the board is in it, pale as milk in the dark, chewing, her breath going up in the cold. Nobody brought her in. In the morning the stall is empty again and the straw is warm.", 0.5, None, None),
    ("MilkFloat", "milk float", "A two-wheeled milk float painted blue with the farm's name on its side, the churns standing in it and the brass measure hung on its hook, the shafts down on the cobbles. The round was never done. Somewhere a whole village is waiting for its milk.", 0.7, None, None, "(1.8,1.8)"),
    ("MilkStand", "milk stand", "A wooden platform at the lane end, cart height, with the churns stood on it for the lorry, and the chalked slate with how many gallons. The lorry never came. The churns are still cold.", 0.5, None, None, "(1.5,1.5)"),
    ("FarmTable", "farmhouse table", "The long table in the farmhouse kitchen, scrubbed white, a great brown teapot, a cottage loaf, a jug of the farm's milk and a dish of its butter, set out for the men coming in from milking.", 0.5, None, None, "(1.5,1.5)"),
    ("FarmDresser", "dresser", "A tall farmhouse dresser with the best willow-pattern plates on the rack and jugs on hooks under them, a drawer half out with the milk book in it, every gallon written down.", 0.8, None, None),
    ("HayBales", "hay bales", "Bales of last summer's hay stacked in the barn, tied with twine, the smell of it sweet and dusty, wisps of it loose on the floor. A cat has made a nest in the top bale and is not in it.", 0.8, None, None, "(1.5,1.5)"),
    ("AppleTree", "apple tree", "An old apple tree in the farm orchard, leaning, lichen on its bark, full of red apples, and the windfalls lying in the grass under it, unbruised. They have been falling for a long time and the grass is not full of them.", 0.25, "PassThroughOnly", None, "(2.0,2.0)"),
]
sys.argv = ['make_feature_defs.py', os.path.join(H, '..', '..', 'staged', 'files', 'Defs', 'CesspitDairy.xml')]
runpy.run_path(os.path.join(H, 'make_feature_defs.py'), init_globals={'ITEMS': ITEMS, 'LAYERS_TO_ZERO': []})
