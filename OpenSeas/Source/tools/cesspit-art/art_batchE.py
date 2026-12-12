# Batch E furniture: the sunken city, the upturned aquarium, the egg orchard, the ship graveyard, the field of bells.
#   python art_batchE.py "<...>/Source/staged/files/Textures/OpenSeas/Cesspit/Features"
import math, random
from furniture_base import *
from PIL import Image, ImageDraw

class CW(C):
    # a canvas of any shape (w x h in drawing units), for features whose drawSize is not square
    def __init__(s, w, h):
        s.W, s.H = w, h; s.im = Image.new('RGBA', (w * S, h * S), (0, 0, 0, 0)); s.d = ImageDraw.Draw(s.im)
    def save(s, name):
        os.makedirs(OUT, exist_ok=True); s.im.resize((s.W, s.H), Image.LANCZOS).save(os.path.join(OUT, name + '.png'))

STONE = (150, 146, 134, 255); STONED = (112, 108, 98, 255); STONEL = (184, 180, 166, 255); WATER = (24, 40, 48, 255)
BRASS = (200, 164, 76, 255); BRASSD = (150, 118, 50, 255); BRASSL = (232, 204, 120, 255); IRON = (60, 62, 68, 255)
RUST = (130, 74, 44, 255); RUSTD = (96, 54, 34, 255); WEED = (60, 96, 56, 255); WEEDL = (90, 130, 70, 255)
GLASS = (150, 200, 196, 110); GLASSE = (90, 150, 140, 200); CHINTZ = (170, 90, 90, 255); CHINTZL = (220, 170, 150, 255)
JELLY = (220, 200, 210, 130); EGG = (240, 230, 214, 255); EGGD = (206, 190, 170, 255); PINK = (226, 170, 180, 255)
BONE = (226, 220, 204, 255); BONED = (190, 182, 162, 255); PAINT = (200, 70, 60, 255); STRAW = (226, 196, 110, 255)
OAK = (168, 120, 74, 255); OL2 = (28, 30, 36, 255)

def chain(c, pts, col=IRON, w=5, step=9):
    # a chain of oval links along a polyline
    for (x0, y0), (x1, y1) in zip(pts, pts[1:]):
        L = math.hypot(x1 - x0, y1 - y0); n = max(1, int(L / step))
        for i in range(n):
            t = (i + 0.5) / n; x, y = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
            if i % 2 == 0: c.e(x - w * 0.7, y - w, x + w * 0.7, y + w, None, ol=col, w=2.2)
            else: c.e(x - w * 0.35, y - w, x + w * 0.35, y + w, None, ol=col, w=2.6)

# ---------------------------------------------------------------- the sunken city
c = C()   # the town well, 3x3: a ring of cut stones, dark water in it, a windlass on two posts with a little roof
c.e(12, 30, 116, 122, STONE, w=4); c.e(26, 44, 102, 108, WATER, w=3)
for k in range(14):
    a = k * 2 * math.pi / 14; x, y = 64 + math.cos(a) * 45, 76 + math.sin(a) * 39
    c.l([(64 + math.cos(a) * 38, 76 + math.sin(a) * 32), (64 + math.cos(a) * 52, 76 + math.sin(a) * 46)], STONED, 1.5)
c.l([(24, 84), (24, 22)], WOODD, 7); c.l([(104, 84), (104, 22)], WOODD, 7)
c.p([(8, 28), (64, 4), (120, 28), (112, 34), (64, 14), (16, 34)], (110, 70, 50, 255))
c.l([(24, 44), (104, 44)], WOOD, 8); c.l([(104, 44), (116, 52), (112, 62)], IRON, 3)
c.l([(64, 44), (64, 70)], (170, 150, 110, 255), 2); c.r(56, 68, 72, 82, WOOD, rad=2); c.l([(56, 74), (72, 74)], IRON, 1.5)
c.save('TownWell')
c = C()   # a statue on a plinth, its face worn smooth, its name worn off the plinth
c.r(28, 92, 100, 124, STONE, rad=2); c.r(34, 98, 94, 118, STONEL, w=1.5)
c.l([(46, 108), (82, 108)], STONED, 1)
c.p([(44, 92), (50, 46), (60, 36), (68, 36), (78, 46), (84, 92)], STONEL)
c.p([(50, 50), (36, 66), (40, 70), (54, 58)], STONEL); c.l([(64, 40), (60, 88)], STONED, 1.5); c.l([(70, 44), (74, 88)], STONED, 1.5)
c.e(54, 10, 74, 36, STONEL)
c.e(58, 18, 62, 22, (170, 166, 152, 255), ol=None); c.e(66, 18, 70, 22, (170, 166, 152, 255), ol=None)
c.l([(54, 24), (40, 50)], WEED, 2); c.l([(74, 30), (88, 60)], WEEDL, 2)
c.save('NamelessStatue')
c = C()   # a fingerpost at a crossing: three arms, the names on them worn away
c.l([(64, 124), (64, 10)], WOODD, 8); c.e(58, 4, 70, 14, WOODD)
c.p([(64, 22), (114, 22), (124, 30), (114, 38), (64, 38)], OAK); c.p([(64, 46), (14, 46), (4, 54), (14, 62), (64, 62)], OAK)
c.p([(64, 72), (108, 66), (118, 74), (110, 82), (64, 86)], OAK)
for y in (30, 54): c.l([(76 if y == 30 else 22, y), (100 if y == 30 else 52, y)], (140, 100, 64, 255), 1.5)
c.l([(74, 78), (96, 75)], (140, 100, 64, 255), 1.5)
c.l([(64, 100), (52, 120)], WEED, 2); c.l([(66, 96), (80, 122)], WEEDL, 2)
c.save('BlankSignpost')
c = C()   # a house's hearth: a stone chimney breast, cold ashes, a crane with a black kettle on its hook
c.r(8, 8, 120, 122, STONE, rad=2); c.r(14, 14, 114, 32, STONEL, w=1.5)
for y in (42, 62, 82, 102):
    c.l([(8, y), (30, y)], STONED, 1.2); c.l([(98, y), (120, y)], STONED, 1.2)
c.r(30, 38, 98, 122, (40, 36, 34, 255), w=3); c.e(40, 100, 88, 122, (110, 104, 96, 255), w=1.5)
c.l([(36, 50), (80, 50), (80, 62)], IRON, 3); c.e(64, 62, 96, 92, (30, 30, 34, 255)); c.l([(96, 70), (106, 64)], (30, 30, 34, 255), 4)
c.save('HouseHearth')

# ---------------------------------------------------------------- the upturned aquarium
def pane(c, label=False):
    c.r(0, 30, 128, 98, GLASS, ol=GLASSE, w=3)
    c.r(0, 26, 128, 34, BRASSD, ol=None); c.r(0, 94, 128, 102, BRASSD, ol=None)
    c.l([(18, 40), (40, 86)], (230, 250, 250, 120), 3); c.l([(30, 38), (46, 70)], (230, 250, 250, 90), 2)
    c.e(84, 56, 94, 66, (60, 80, 80, 70), ol=None)     # a nose-print, from outside
    if label:
        c.r(42, 50, 86, 76, BRASS, w=2); c.r(46, 54, 82, 72, BRASSL, w=0)
        for y in (59, 63, 67): c.l([(50, y), (78, y)], (120, 96, 40, 255), 1.2)
c = C(); pane(c); c.save('TankGlass')
c = C(); pane(c, True); c.save('TankLabel')
c = C()   # the dry air in a tank: still, a little warm with lamplight, a few motes of dust hanging in it
c.r(0, 0, 128, 128, (236, 220, 180, 24), ol=None)
rng = random.Random(7)
for k in range(9):
    x, y = rng.uniform(10, 118), rng.uniform(10, 118); c.e(x - 1.6, y - 1.6, x + 1.6, y + 1.6, (250, 240, 210, 150), ol=None)
c.save('TankAir')
c = C()   # a standard lamp with a fringed shade, lit
c.e(40, 112, 88, 124, (90, 70, 50, 255)); c.l([(64, 118), (64, 46)], BRASS, 5)
c.p([(36, 50), (92, 50), (80, 14), (48, 14)], (238, 206, 150, 255))
for x in range(38, 92, 5): c.l([(x, 50), (x, 58)], (190, 120, 80, 255), 1.5)
c.e(54, 40, 74, 52, (255, 246, 200, 255), ol=None)
c.save('ExhibitLamp')
c = C()   # a fireside armchair in faded chintz, an antimacassar on its back
c.r(20, 20, 108, 70, CHINTZ, rad=10); c.r(42, 22, 86, 40, (240, 236, 224, 255), w=1.5)
c.r(10, 52, 34, 112, CHINTZ, rad=8); c.r(94, 52, 118, 112, CHINTZ, rad=8); c.r(30, 64, 98, 104, CHINTZL, rad=6)
for x, y in ((50, 80), (72, 88), (60, 94)): c.e(x - 4, y - 4, x + 4, y + 4, CHINTZ, ol=None)
c.l([(18, 112), (18, 124)], WOODD, 5); c.l([(110, 112), (110, 124)], WOODD, 5)
c.save('ExhibitChair')
c = C()   # a little round table with a lace cloth, a cup and saucer, a plate with one biscuit
c.l([(64, 80), (64, 120)], WOODD, 6); c.l([(44, 122), (84, 122)], WOODD, 5)
c.e(10, 30, 118, 92, (244, 240, 230, 255), w=2.5)
for k in range(18):
    a = k * 2 * math.pi / 18; c.e(64 + math.cos(a) * 52 - 3, 61 + math.sin(a) * 29 - 3, 64 + math.cos(a) * 52 + 3, 61 + math.sin(a) * 29 + 3, None, ol=(200, 196, 186, 255), w=1)
c.e(30, 48, 58, 66, (250, 250, 250, 255), w=1.5); c.e(36, 46, 52, 58, (220, 236, 240, 255), w=1.5)
c.e(70, 52, 98, 70, (250, 250, 250, 255), w=1.5); c.e(78, 54, 90, 64, (200, 160, 100, 255), w=1)
c.save('ExhibitTable')
c = C()   # a narrow iron bed, made up, a patchwork quilt, the pillow plumped and never slept on
c.r(16, 4, 112, 124, None, ol=IRON, w=4); c.l([(16, 14), (112, 14)], IRON, 3); c.l([(16, 116), (112, 116)], IRON, 3)
c.r(22, 18, 106, 40, (246, 244, 236, 255), rad=6)
c.r(20, 40, 108, 114, (200, 190, 170, 255), w=2)
cols = [(180, 90, 90, 255), (90, 120, 160, 255), (200, 180, 110, 255), (110, 150, 110, 255)]
for i in range(4):
    for j in range(4): c.r(22 + i * 21.5, 42 + j * 18, 22 + (i + 1) * 21.5, 42 + (j + 1) * 18, cols[(i + j) % 4], w=1)
c.save('ExhibitBed')
c = CW(256, 128)   # the painted backdrop on a tank's back wall, 3x1: a little painted town, hills, a little painted door
c.r(4, 8, 252, 120, (150, 196, 220, 255), w=4)
c.p([(4, 80), (60, 50), (120, 72), (180, 46), (252, 76), (252, 120), (4, 120)], (120, 170, 110, 255), w=1.5)
rng = random.Random(3)
for k in range(9):
    x = 14 + k * 26 + rng.uniform(-3, 3); h = rng.uniform(20, 34); col = rng.choice([(236, 220, 190, 255), (220, 180, 160, 255), (240, 236, 220, 255)])
    c.r(x, 112 - h, x + 20, 112, col, w=1.5); c.p([(x - 2, 112 - h), (x + 10, 100 - h), (x + 22, 112 - h)], (170, 80, 70, 255), w=1.5)
    c.r(x + 6, 100 - h * 0.3, x + 12, 106 - h * 0.3, (60, 70, 90, 255), w=0)
c.e(200, 16, 222, 38, (250, 236, 150, 255), w=1.5)
c.r(116, 74, 140, 116, (120, 60, 50, 255), w=2); c.e(132, 94, 136, 98, BRASS, ol=None)    # the little painted door
c.save('PaintedTown')

# ---------------------------------------------------------------- the egg orchard
def eggtree_branch(c, x0, y0, x1, y1, w):
    c.l([(x0, y0), (x1, y1)], BONE, w); c.l([(x0, y0), (x1, y1)], BONED, max(1, w * 0.3))
c = C()   # a sapling: a thin pale stem, a few twigs, eggs as small as peas
eggtree_branch(c, 64, 124, 62, 40, 6); eggtree_branch(c, 63, 80, 36, 54, 3); eggtree_branch(c, 63, 66, 92, 40, 3); eggtree_branch(c, 62, 46, 50, 18, 2.5)
for x, y in ((36, 60), (92, 46), (50, 24), (44, 52), (80, 50), (62, 36)):
    c.e(x - 4, y - 4, x + 4, y + 5, JELLY, ol=None); c.e(x - 2.5, y - 2, x + 2.5, y + 3.5, EGG, w=1)
c.e(50, 118, 78, 126, (180, 130, 140, 255), ol=None)
c.save('EggSapling')
c = C()   # an orchard ladder: two rails to a point and a single prop leg
c.l([(30, 124), (62, 8)], OAK, 6); c.l([(94, 124), (66, 8)], OAK, 6); c.l([(64, 10), (112, 120)], WOODD, 5)
for k in range(7):
    t = (k + 0.7) / 8; y = 124 - t * 112; c.l([(30 + t * 32, y), (94 - t * 28, y)], WOODD, 4)
c.save('OrchardLadder')
c = C()   # crates of eggs packed in straw, stacked, the jelly gone dry and shiny on them
for (x0, y0) in ((8, 64), (66, 64), (36, 14)):
    c.r(x0, y0, x0 + 56, y0 + 56, OAK, w=3); c.r(x0 + 4, y0 + 4, x0 + 52, y0 + 20, STRAW, w=1.5)
    for i in range(4): c.e(x0 + 6 + i * 12, y0 + 4, x0 + 16 + i * 12, y0 + 18, EGG, w=1.2)
    c.l([(x0, y0 + 36), (x0 + 56, y0 + 36)], WOODD, 2)
c.save('EggCrate')
c = C()   # spent shells and a puddle of jelly where a clutch fell and hatched
c.e(14, 44, 116, 108, JELLY, ol=None); c.e(30, 54, 98, 98, (232, 210, 220, 110), ol=None)
rng = random.Random(11)
for k in range(9):
    x, y = rng.uniform(24, 104), rng.uniform(50, 102); r = rng.uniform(6, 11)
    c.p([(x - r, y), (x - r * 0.6, y - r * 0.8), (x - r * 0.1, y - r * 0.3), (x + r * 0.3, y - r * 0.9), (x + r, y - r * 0.2), (x + r * 0.7, y + r * 0.6), (x - r * 0.5, y + r * 0.6)], EGG, w=1.5)
c.save('SpentShells')
c = C()   # a great egg, as big as a diver, in its skin of jelly; something curled up dark inside, moving
c.e(6, 8, 122, 124, JELLY, ol=(200, 170, 180, 160), w=2)
c.e(20, 16, 108, 120, EGG, w=3); c.e(34, 28, 80, 70, (250, 244, 234, 255), ol=None)
c.e(44, 56, 96, 104, (150, 120, 120, 120), ol=None); c.e(56, 66, 76, 84, (120, 90, 96, 140), ol=None)
c.l([(70, 98), (88, 88), (92, 72)], (120, 90, 96, 140), 4)
c.save('GreatEgg')

# ---------------------------------------------------------------- the ship graveyard
c = C()   # a figurehead lying on her back in the silt: a carved woman, arms crossed, paint flaking, weed in her hair
c.p([(20, 116), (8, 70), (18, 30), (40, 12), (64, 22), (84, 60), (98, 110), (70, 124)], (190, 170, 140, 255))
c.e(26, 14, 56, 44, (214, 190, 160, 255)); c.l([(28, 30), (16, 64), (12, 96)], (120, 70, 40, 255), 7)
c.p([(36, 50), (72, 46), (80, 70), (40, 74)], (60, 90, 140, 255)); c.l([(34, 62), (74, 58)], (214, 190, 160, 255), 6)
c.p([(40, 78), (84, 74), (96, 112), (52, 118)], (150, 40, 40, 255)); c.e(70, 86, 84, 100, (190, 170, 140, 255), ol=None)
c.e(34, 24, 38, 28, IRON, ol=None); c.e(44, 22, 48, 26, IRON, ol=None)
c.l([(16, 40), (6, 20)], WEED, 3); c.l([(20, 36), (14, 8)], WEEDL, 2); c.l([(96, 110), (120, 120)], WEED, 3)
c.save('Figurehead')
c = C()   # a ship's wheel, half sunk, its spokes standing out of the silt
c.e(10, 10, 118, 118, None, ol=WOODD, w=10); c.e(46, 46, 82, 82, WOOD, w=3); c.e(58, 58, 70, 70, BRASS, w=1.5)
for k in range(8):
    a = k * math.pi / 4 + 0.2
    c.l([(64 + math.cos(a) * 16, 64 + math.sin(a) * 16), (64 + math.cos(a) * 62, 64 + math.sin(a) * 62)], WOOD, 6)
    c.e(64 + math.cos(a) * 62 - 4, 64 + math.sin(a) * 62 - 4, 64 + math.cos(a) * 62 + 4, 64 + math.sin(a) * 62 + 4, WOOD, w=1.5)
c.p([(0, 98), (40, 88), (90, 96), (128, 90), (128, 128), (0, 128)], (110, 104, 92, 255), ol=None)
c.save('ShipsWheel')
c = C()   # a rudder torn off its sternpost, the iron pintles still on it
c.p([(30, 8), (60, 8), (60, 22), (110, 30), (116, 112), (40, 122), (30, 110)], WOOD)
for y in (40, 64, 88): c.l([(40, y), (110, y + 4)], WOODD, 2)
for y in (20, 60, 100): c.r(18, y, 42, y + 8, RUST, w=1.5); c.l([(18, y + 4), (8, y + 4)], RUSTD, 4)
c.l([(70, 50), (90, 110)], WEED, 3)
c.save('Rudder')
c = C()   # a heap of anchor chain, links as long as an arm, rusted together
rng = random.Random(5)
c.e(10, 70, 118, 124, (100, 90, 80, 200), ol=None)
for k in range(5):
    pts = [(rng.uniform(10, 118), rng.uniform(40, 118)) for _ in range(4)]
    chain(c, pts, RUST if k % 2 else RUSTD, w=7, step=12)
chain(c, [(64, 70), (70, 30), (60, 4)], RUST, w=7, step=12)
c.save('ChainHeap')
c = CW(140, 256)   # a rowing boat, 2x4: planked, half full of silt, its thwarts, one oar left in it
c.p([(70, 6), (110, 50), (124, 140), (114, 230), (26, 230), (16, 140), (30, 50)], WOOD, w=5)
c.p([(70, 22), (100, 56), (110, 140), (102, 218), (38, 218), (30, 140), (40, 56)], (110, 100, 86, 255), w=2)
for y in (80, 140, 196): c.r(28, y, 112, y + 12, WOODD, w=2)
c.l([(48, 40), (94, 236)], OAK, 6); c.r(84, 210, 102, 246, OAK, rad=3, w=2)
c.l([(30, 100), (50, 160)], WEED, 3); c.l([(100, 60), (90, 120)], WEEDL, 2)
c.save('SunkDinghy')
c = C()   # the ribs of a boat standing out of the silt, nothing else left of her
c.l([(64, 4), (64, 124)], WOODD, 8)
for k in range(7):
    y = 14 + k * 16; w = 46 - abs(k - 3) * 6
    c.l([(64, y), (64 - w, y + 6), (64 - w - 4, y + 14)], WOOD, 5); c.l([(64, y), (64 + w, y + 6), (64 + w + 4, y + 14)], WOOD, 5)
c.l([(20, 80), (28, 120)], WEED, 3); c.l([(100, 40), (110, 70)], WEEDL, 2)
c.save('HullRibs')

# ---------------------------------------------------------------- the field of bells
c = C()   # a diving bell standing on its rim, its chain going straight up taut into the dark
chain(c, [(64, 0), (64, 30)], IRON, w=5, step=8)
c.p([(30, 112), (36, 50), (50, 34), (78, 34), (92, 50), (98, 112)], BRASS); c.r(22, 108, 106, 120, BRASSD, rad=3)
c.e(56, 26, 72, 40, BRASSD)
for x in (48, 80): c.e(x - 9, 64, x + 9, 82, (20, 26, 30, 255), ol=BRASSD, w=3)
c.l([(40, 96), (88, 96)], BRASSD, 2); c.l([(44, 50), (44, 104)], BRASSL, 2)
c.save('UprightBell')
c = C()   # a chain hanging down out of the black onto the silt, and the slack of it heaped where it ends
chain(c, [(64, 0), (64, 84)], (150, 150, 160, 255), w=7, step=10)
chain(c, [(64, 84), (36, 100), (58, 118), (94, 106), (72, 92)], (120, 110, 104, 255), w=7, step=10)
c.save('ChainDown')
c = C()   # a bathysphere, 2x2: a steel ball with three thick portholes and a hatch bolted from inside, its cable gone up
c.l([(64, 0), (64, 20)], IRON, 4)
c.e(12, 14, 116, 118, (110, 120, 128, 255), w=4); c.e(26, 26, 74, 66, (150, 160, 168, 255), ol=None)
for (x, y, r) in ((64, 76, 13), (36, 86, 9), (92, 86, 9)): c.e(x - r, y - r, x + r, y + r, (16, 22, 28, 255), ol=(170, 150, 90, 255), w=4)
c.e(46, 24, 82, 52, (90, 100, 108, 255), w=3)
for k in range(8):
    a = k * math.pi / 4; c.e(64 + math.cos(a) * 15 - 2, 38 + math.sin(a) * 11 - 2, 64 + math.cos(a) * 15 + 2, 38 + math.sin(a) * 11 + 2, IRON, ol=None)
c.save('Bathysphere')
c = C()   # cast-iron ballast weights, slipped off a bell's skirt and left in a row in the silt
for i, (x, y) in enumerate(((12, 60), (46, 70), (80, 58), (30, 92))):
    c.p([(x, y + 10), (x + 8, y), (x + 34, y), (x + 40, y + 10), (x + 34, y + 22), (x + 6, y + 22)], (54, 54, 60, 255))
    c.e(x + 16, y + 6, x + 24, y + 12, (80, 80, 88, 255), w=1.5); c.l([(x + 4, y + 22), (x + 36, y + 22)], RUSTD, 2)
c.save('BallastWeights')
c = C()   # an air hose, red rubber, in loose coils on the silt, a brass coupling at its end and nothing on it
for r in (50, 40, 30):
    c.e(64 - r, 70 - r * 0.7, 64 + r, 70 + r * 0.7, None, ol=(150, 60, 50, 255), w=8)
c.l([(114, 70), (124, 40), (110, 16)], (150, 60, 50, 255), 8); c.r(102, 6, 122, 20, BRASS, rad=3, w=2)
c.save('AirHose')
print('drawn')
