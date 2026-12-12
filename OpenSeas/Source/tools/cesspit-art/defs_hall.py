# The drowned hall (round 12), into staged/files/Defs/CesspitHall.xml:   python defs_hall.py
import runpy, sys, os
H = os.path.dirname(os.path.abspath(__file__))
ITEMS = [
    ("EmptyPlinth", "empty plinth", "A stone plinth in the drowned hall with nobody on it, the shape of two boots worn into the top of it as if somebody had stood there a very long time and then stepped down. It is the right height for you.", 0.4, None, None),
    ("NameTablet", "tablet of names", "A tall stone tablet cut with names in close columns, hundreds of them, very small, the names of divers. The newest ones at the bottom are sharp-edged and fresh, and there is room left under them.", 0.7, None, None),
    ("Brazier", "brazier", "A bronze brazier on three legs between the colonnades, cold, its coals gone grey. Somebody keeps it laid.", 0.4, None, None),
    ("BrazierLit", "brazier, lit", "A bronze brazier burning in the drowned hall at night, a real fire under all that water, throwing the shadows of the stone divers long across the flags, all of them pointing down.", 0.4, None, "(255,170,80,0)"),
    ("FallenColumn", "fallen column", "The drums of a fluted column lying in a line where it fell, and its capital beside them. Nothing pushed it. It fell, the way things fall here, slowly, over a hundred years.", 0.5, "PassThroughOnly", None, "(1.6,1.6)"),
    ("StatueHead", "stone helmet", "The fallen head of one of the stone divers, a helmet of stone lying on its side with the face-glass cut into it, and whichever way you turn it, it is looking down.", 0.4, None, None),
]
sys.argv = ['make_feature_defs.py', os.path.join(H, '..', '..', 'staged', 'files', 'Defs', 'CesspitHall.xml')]
runpy.run_path(os.path.join(H, 'make_feature_defs.py'), init_globals={'ITEMS': ITEMS, 'LAYERS_TO_ZERO': []})
