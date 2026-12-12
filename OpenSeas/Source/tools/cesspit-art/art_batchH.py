# Batch H set pieces for the natural places: the leviathan's road, the brine lake, the drowned sky, the upside-down sea.
#   python art_batchH.py "<...>/Source/staged/files/Textures/OpenSeas/Cesspit/Features"
import math, random
from furniture_base import *
BONE = (226, 214, 186, 255); BONED = (186, 170, 136, 255); BONEL = (244, 236, 214, 255)
SCALE = (58, 70, 84, 255); SCALED = (38, 46, 58, 255); SHEEN = (110, 150, 170, 255)
SEAL = (104, 98, 92, 255); SEALD = (76, 70, 66, 255); SEALL = (140, 134, 126, 255); SALT = (240, 236, 226, 255)

# ---- the leviathan's road
c = C()   # a shed scale: a shield of horn as broad as a door, growth rings on it, its edge chipped, a sheen like oil
c.p([(64, 6), (112, 30), (120, 78), (92, 118), (64, 124), (36, 118), (8, 78), (16, 30)], SCALE)
for k, f in enumerate((0.78, 0.56, 0.34)):
    pts = [(64 + (x - 64) * f, 64 + (y - 64) * f + 8 * (1 - f)) for x, y in [(64, 6), (112, 30), (120, 78), (92, 118), (64, 124), (36, 118), (8, 78), (16, 30)]]
    c.p(pts, None, ol=SCALED, w=2)
c.l([(40, 30), (60, 22), (84, 26)], SHEEN, 4); c.l([(30, 46), (42, 40)], SHEEN, 3)
c.p([(92, 118), (100, 108), (104, 116)], (0, 0, 0, 0), ol=OL, w=0)
c.save('ShedScale')
c = C()   # a vertebra of something bigger than a whale: a thick disc of bone with its wings and its spine
c.p([(10, 70), (40, 58), (40, 80)], BONED); c.p([(118, 70), (88, 58), (88, 80)], BONED)
c.p([(52, 40), (64, 4), (76, 40)], BONED)
c.e(30, 36, 98, 110, BONE); c.e(40, 46, 88, 100, BONEL, w=2); c.e(54, 60, 74, 82, BONED, w=2)
c.l([(46, 92), (58, 100)], BONED, 2); c.l([(80, 50), (86, 60)], BONED, 2)
c.save('Vertebra')

# ---- the brine lake
c = C()   # a seal pickled at the brine's edge: lying on its side, glossy and whole, a crust of salt round it
rng = random.Random(7)
for k in range(26):
    x, y = rng.uniform(10, 118), rng.uniform(76, 120); s = rng.uniform(3, 7)
    c.p([(x, y - s), (x + s * 0.8, y), (x, y + s * 0.6), (x - s * 0.8, y)], SALT, w=1)
c.p([(14, 82), (30, 62), (64, 54), (96, 58), (112, 70), (120, 66), (124, 80), (112, 86), (94, 94), (60, 98), (28, 96)], SEAL)
c.p([(24, 84), (44, 74), (80, 72), (104, 80), (90, 90), (56, 94), (30, 92)], SEALL, w=0)
c.p([(42, 92), (34, 108), (52, 100)], SEALD, w=2); c.p([(110, 70), (124, 60), (126, 70)], SEALD, w=2)
c.e(14, 72, 30, 86, SEAL, w=2); c.l([(18, 78), (22, 77)], OL, 2); c.l([(10, 82), (4, 80)], (200, 200, 200, 255), 1); c.l([(10, 84), (3, 86)], (200, 200, 200, 255), 1)
c.save('PickledSeal')

# ---- the drowned sky
c = C()   # a kite come down: red and yellow diamond, its cross-sticks showing, a long tail of paper bows
c.p([(64, 6), (100, 46), (64, 104), (28, 46)], (206, 60, 50, 255))
c.p([(64, 6), (100, 46), (64, 46)], (236, 196, 70, 255), w=2); c.p([(64, 46), (28, 46), (64, 104)], (236, 196, 70, 255), w=2)
c.l([(64, 6), (64, 104)], WOODD, 2); c.l([(28, 46), (100, 46)], WOODD, 2)
pts = [(64, 104)]
for k in range(1, 7): pts.append((64 + math.sin(k * 1.1) * 18 + k * 6, 104 + k * 4))
c.l(pts, (230, 226, 210, 255), 1.5)
for x, y in pts[1::1]:
    c.p([(x - 6, y - 3), (x, y), (x - 6, y + 3)], (60, 110, 190, 255), w=1); c.p([(x + 6, y - 3), (x, y), (x + 6, y + 3)], (60, 110, 190, 255), w=1)
c.l([(100, 46), (124, 12)], (230, 226, 210, 255), 1)
c.save('LostKite')

# ---- the upside-down sea
c = C()   # an oar dipping down through the bright floor from a boat above: the blade, wet, dripping, a ring of ripples
c.e(26, 92, 102, 120, None, ol=(220, 236, 244, 255), w=2); c.e(38, 98, 90, 116, None, ol=(200, 224, 236, 255), w=2)
c.l([(64, 4), (64, 70)], WOOD, 8); c.l([(62, 4), (62, 70)], (160, 118, 76, 255), 2)
c.p([(52, 62), (76, 62), (80, 104), (64, 112), (48, 104)], WOOD); c.l([(64, 66), (64, 104)], WOODD, 2)
for x, y in ((56, 116), (70, 120), (62, 124)): c.e(x - 2, y - 2, x + 2, y + 2, (220, 240, 250, 255), w=1)
c.save('DippedOar')
