# Round 46 of the perfect cesspit: the fire mouths round the oven of the drowned pottery's bottle kiln, the little brick
# arches the firemen stoked through. Cold and black by day; at night they glow, all of them, as if for a firing.
#   python art_firemouth.py "<...>/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *

BRICK = (150, 84, 60, 255); BRICKD = (100, 52, 36, 255); MORTAR = (190, 170, 150, 255)

def firemouth(lit):
    c = C()
    if lit: c.e(6, 6, 122, 122, (255, 150, 60, 70), ol=None, w=0)
    c.r(22, 30, 106, 104, BRICK, ol=BRICKD, w=3)                                 # the brick face, from above
    for y in (48, 66, 84):
        c.l([(24, y), (104, y)], MORTAR, 2)
    for y0, xs in ((30, (44, 68, 92)), (48, (34, 58, 82)), (66, (44, 68, 92)), (84, (34, 58, 82))):
        for x in xs: c.l([(x, y0 + 2), (x, y0 + 16)], MORTAR, 2)
    c.e(40, 50, 88, 98, BRICKD, ol=BRICKD, w=2)                                 # the arch of the mouth
    inner = (255, 170, 60, 255) if lit else (34, 30, 30, 255)
    c.e(46, 58, 82, 96, inner, ol=None, w=0)
    if lit:
        c.e(54, 68, 74, 92, (255, 236, 140, 255), ol=None, w=0)                 # the heart of the fire
    for x in (50, 58, 66, 74):
        c.l([(x, 60), (x, 94)], (60, 56, 56, 255) if not lit else (120, 60, 30, 255), 3)   # the grate bars
    c.e(28, 98, 52, 116, (40, 40, 44, 255), ol=None, w=0)                       # a heap of coal by it
    c.e(36, 94, 60, 110, (56, 56, 60, 255), ol=None, w=0)
    c.save('FiremouthLit' if lit else 'Firemouth')

firemouth(False); firemouth(True)
print('ok')
