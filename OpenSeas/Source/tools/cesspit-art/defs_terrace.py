# The terraced houses (round 8), into staged/files/Defs/CesspitTerrace.xml:   python defs_terrace.py
import runpy, sys, os
H = os.path.dirname(os.path.abspath(__file__))
ITEMS = [
    ("ParlourGrate", "parlour grate", "The little cast-iron fireplace in the front parlour of a terraced house, green tiles either side, a clock and two china dogs on the mantelpiece. The fire is laid and not lit. The parlour was kept for best, and best never came.", 0.4, None, None),
    ("Aspidistra", "aspidistra", "An aspidistra in a brass pot on a bamboo table in the front window, as there was in every front window down the street. It has gone on growing in the dark, slowly, as aspidistras do, and it has never once been watered.", 0.3, None, None),
    ("KitchenRange", "kitchen range", "The black-leaded range in the back kitchen of a terraced house, the oven door, the kettle on the hob, the brass knobs polished every Friday, a rag rug in front of it. The oven is warm. Something is in it.", 0.6, None, None),
    ("KitchenTable", "kitchen table", "A kitchen table in red check oilcloth, a brown teapot in a knitted cosy, a loaf on its board and a jam jar of flowers from the yard. Somebody laid it for tea. Everybody in the street was having their tea.", 0.5, None, None),
    ("Mangle", "mangle", "An iron mangle in a back yard with its great wheel and its wooden rollers, a sheet half through it, wrung out and still dripping. Every Monday, washday, down the whole street.", 0.5, None, None),
]
sys.argv = ['make_feature_defs.py', os.path.join(H, '..', '..', 'staged', 'files', 'Defs', 'CesspitTerrace.xml')]
runpy.run_path(os.path.join(H, 'make_feature_defs.py'), init_globals={'ITEMS': ITEMS, 'LAYERS_TO_ZERO': []})
