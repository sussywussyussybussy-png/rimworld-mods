# Batch D furniture: the watermill, the pottery, the ropewalk, the apiary and the canal lock.
#   python art_batchD.py "<...>/Source/staged/files/Textures/OpenSeas/Cesspit/Features"
import math, random
from furniture_base import *
OAK = (168, 120, 74, 255); OAKD = (120, 84, 52, 255); IRON = (60, 62, 68, 255); BRICK = (170, 82, 60, 255); BRICKD = (128, 58, 44, 255)
SACK = (206, 186, 140, 255); SACKD = (166, 146, 104, 255); MEAL = (244, 240, 228, 255); TAG = (190, 150, 100, 255); PAPER = (226, 220, 200, 255)
CLAY = (150, 128, 112, 255); CLAYD = (118, 98, 86, 255); GREENWARE = (176, 172, 160, 255); SLIP = (220, 206, 180, 255); FIRECLAY = (204, 180, 140, 255)
HEMP = (196, 172, 112, 255); HEMPD = (150, 128, 80, 255); TAR = (40, 34, 30, 255); ROPE = (186, 150, 96, 255); ROPED = (140, 108, 66, 255)
LEAF = (98, 136, 70, 255); LEAFD = (70, 104, 52, 255); BARK = (96, 80, 66, 255); WHITE = (236, 236, 228, 255); WHITED = (196, 196, 188, 255)
HONEY = (226, 160, 40, 255); TINC = (192, 198, 204, 255); GREENP = (40, 92, 60, 255); REDP = (170, 40, 40, 255); YEL = (230, 190, 60, 255); BLUEP = (40, 70, 130, 255)

class CC(C):
    # a canvas of another shape (w x h in the same 4x units), for a long thing like a narrowboat
    def __init__(s, w, h): s.im = Image.new('RGBA', (w * S, h * S), (0, 0, 0, 0)); s.d = ImageDraw.Draw(s.im); s.w = w; s.h = h
    def save(s, name):
        os.makedirs(OUT, exist_ok=True); s.im.resize((s.w, s.h), Image.LANCZOS).save(os.path.join(OUT, name + '.png'))

def tag(c, x, y, s=1.0):
    c.r(x, y, x + 9 * s, y + 6 * s, PAPER, w=1); c.l([(x, y + 1), (x - 4 * s, y - 3 * s)], (120, 100, 70, 255), 1)

def sack(c, x, y, w=26, h=34, col=SACK):
    c.p([(x + 4, y + 8), (x + w / 2 - 3, y + 2), (x + w / 2 + 3, y + 2), (x + w - 4, y + 8), (x + w, y + h - 6), (x + w - 4, y + h), (x + 4, y + h), (x, y + h - 6)], col)
    c.l([(x + w / 2 - 5, y + 7), (x + w / 2 + 5, y + 7)], SACKD, 2)

# ------------------------------------------------------------------ the watermill
c = C()   # the waterwheel: a great wooden wheel of buckets on its axle, standing in a dry wheel pit (front view)
c.r(4, 104, 124, 124, (100, 100, 104, 255), rad=2)                 # the pit's stone kerb
c.e(8, 8, 120, 120, None, OAKD, 10); c.e(16, 16, 112, 112, None, OAK, 3)
for k in range(24):
    a = math.radians(k * 15)
    x0, y0, x1, y1 = 64 + math.cos(a) * 50, 64 + math.sin(a) * 50, 64 + math.cos(a) * 62, 64 + math.sin(a) * 62
    c.l([(x0, y0), (x1, y1)], OAKD, 5)
for k in range(8):
    a = math.radians(k * 45 + 10)
    c.l([(64, 64), (64 + math.cos(a) * 50, 64 + math.sin(a) * 50)], OAK, 6)
c.e(52, 52, 76, 76, OAKD); c.e(58, 58, 70, 70, IRON, w=2)
c.l([(64, 64), (64, 120)], (90, 90, 96, 255), 4)                     # the axle's bearing post
c.save('MillWheel')
c = C()   # the great spur wheel, seen from above: a wooden wheel with oak cogs round its rim, on the upright shaft
for k in range(36):
    a = math.radians(k * 10)
    c.l([(64 + math.cos(a) * 52, 64 + math.sin(a) * 52), (64 + math.cos(a) * 62, 64 + math.sin(a) * 62)], (196, 160, 110, 255), 6)
c.e(10, 10, 118, 118, OAK, w=4); c.e(24, 24, 104, 104, None, OAKD, 3)
for k in range(4):
    a = math.radians(k * 45 + 20)
    c.l([(64 - math.cos(a) * 44, 64 - math.sin(a) * 44), (64 + math.cos(a) * 44, 64 + math.sin(a) * 44)], OAKD, 9)
c.r(50, 50, 78, 78, (90, 70, 50, 255), w=3); c.e(56, 56, 72, 72, IRON, w=2)
c.save('SpurWheel')
c = C()   # the sack hoist: a chain down from the dark through the trap doors, a sack on its hook
c.l([(64, 0), (64, 58)], IRON, 4)
for y in range(4, 56, 8): c.e(60, y, 68, y + 8, None, IRON, 2)
c.p([(54, 56), (74, 56), (70, 66), (58, 66)], IRON)
sack(c, 46, 62, 36, 44); tag(c, 74, 80)
c.p([(6, 112), (60, 108), (60, 122), (6, 126)], OAK); c.p([(68, 108), (122, 112), (122, 126), (68, 122)], OAK)
c.l([(6, 112), (60, 108)], OAKD, 2); c.l([(68, 108), (122, 112)], OAKD, 2)
c.save('SackHoist')
c = C()   # grain sacks against the wall, each tied with a name on its tag
sack(c, 6, 58, 40, 62); sack(c, 44, 54, 40, 66, (196, 176, 130, 255)); sack(c, 82, 60, 40, 60)
sack(c, 24, 14, 40, 48, (214, 194, 150, 255)); sack(c, 62, 16, 40, 46)
for x, y in ((30, 70), (68, 66), (104, 74), (48, 26), (86, 28)): tag(c, x, y, 1.3)
c.save('GrainSacks')
c = C()   # a meal ark: a wooden bin with its lid propped up, full to the brim with old white meal, a scoop in it
c.r(12, 52, 116, 116, OAK, rad=2); c.l([(12, 70), (116, 70)], OAKD, 2); c.l([(12, 94), (116, 94)], OAKD, 2)
c.l([(22, 116), (22, 124)], OAKD, 6); c.l([(106, 116), (106, 124)], OAKD, 6)
c.p([(12, 52), (116, 52), (104, 8), (24, 8)], (150, 108, 66, 255))
c.e(18, 44, 110, 60, MEAL, w=2); c.l([(70, 50), (92, 36)], TINC, 5); c.e(62, 46, 76, 56, TINC, w=1.5)
c.save('MealArk')

# ------------------------------------------------------------------ the pottery
c = C()   # a kick wheel: the potter's seat, the heavy kick wheel underneath, the wheel head with a pot still on it
c.e(36, 104, 110, 124, (90, 90, 96, 255)); c.l([(73, 112), (73, 62)], IRON, 5)
c.r(8, 70, 40, 78, OAK); c.l([(14, 78), (14, 120)], OAKD, 5); c.l([(34, 78), (34, 120)], OAKD, 5)
c.r(44, 54, 122, 66, OAK); c.l([(50, 66), (50, 122)], OAKD, 5); c.l([(116, 66), (116, 122)], OAKD, 5)
c.e(56, 48, 90, 58, CLAYD, w=2)
c.p([(62, 50), (60, 34), (66, 22), (64, 14), (82, 14), (80, 22), (86, 34), (84, 50)], GREENWARE)
c.l([(64, 22), (82, 22)], CLAYD, 1.5)
c.save('KickWheel')
c = C()   # a drying rack: ware boards of grey unfired pots, jugs and bowls set out to stiffen
c.r(10, 8, 118, 122, None, OAKD, 5)
for y in (40, 76, 112):
    c.r(10, y, 118, y + 6, OAK)
    rng = random.Random(y)
    x = 16
    while x < 108:
        w = rng.choice((14, 16, 20)); h = rng.choice((14, 18, 24))
        if rng.random() < 0.5: c.p([(x, y), (x + 2, y - h), (x + w - 2, y - h), (x + w, y)], GREENWARE, w=1.5)
        else: c.e(x, y - h, x + w, y + 2, GREENWARE, w=1.5)
        x += w + 4
c.save('GreenwareRack')
c = C()   # a shelf of pots made to order and never fired, upside down, a name scratched in each foot
c.r(6, 10, 122, 120, None, OAKD, 5)
for y in (46, 84, 118):
    c.r(6, y, 122, y + 5, OAK)
    for i, x in enumerate(range(12, 108, 24)):
        c.p([(x, y), (x + 4, y - 26), (x + 16, y - 26), (x + 20, y)], (186, 170, 150, 255), w=1.5)
        c.l([(x + 6, y - 22), (x + 14, y - 22)], CLAYD, 1.2)
        if (i + y) % 3 == 0: tag(c, x + 6, y - 14, 0.8)
c.save('UnfiredPots')
c = C()   # the slip tank: a sunk brick tank of creamy slip, a paddle left in it
c.r(4, 20, 124, 120, BRICK, rad=3); c.r(14, 30, 114, 110, SLIP, w=2)
for y in range(20, 124, 10): c.l([(4, y), (14, y)], BRICKD, 1); c.l([(114, y), (124, y)], BRICKD, 1)
c.e(30, 50, 70, 70, (232, 222, 200, 255), w=1); c.e(60, 80, 96, 96, (232, 222, 200, 255), w=1)
c.l([(80, 64), (118, 6)], OAK, 6); c.r(68, 58, 90, 80, OAK, w=2)
c.save('SlipTank')
c = C()   # the clay store: a heap of wet clay under old sacking, a spade stood in it
c.p([(6, 120), (20, 70), (50, 46), (84, 50), (112, 76), (122, 120)], CLAY)
c.p([(30, 62), (54, 48), (84, 52), (100, 66), (70, 74), (40, 76)], SACKD, w=2)
c.l([(84, 60), (100, 10)], OAK, 5); c.p([(76, 60), (92, 60), (90, 84), (78, 84)], (150, 156, 160, 255), w=2)
c.l([(14, 100), (40, 96)], CLAYD, 2); c.l([(70, 104), (110, 100)], CLAYD, 2)
c.save('ClayHeap')
c = C()   # stacks of saggars: the fireclay boxes the ware is fired in, stacked in bungs, empty
for bx, n in ((8, 4), (46, 5), (84, 3)):
    for k in range(n):
        y = 116 - (k + 1) * 22
        c.r(bx, y, bx + 36, y + 22, FIRECLAY, w=2); c.l([(bx + 2, y + 4), (bx + 34, y + 4)], (170, 146, 108, 255), 1.5)
c.save('SaggarStack')
c = C()   # the wedging bench: a slab of clay cut through by the wire hung over it
c.r(6, 56, 122, 70, OAK); c.l([(14, 70), (14, 122)], OAKD, 6); c.l([(114, 70), (114, 122)], OAKD, 6)
c.p([(28, 56), (30, 30), (64, 26), (98, 32), (100, 56)], CLAY); c.l([(64, 26), (62, 56)], CLAYD, 2)
c.l([(108, 18), (108, 56)], OAKD, 4); c.l([(108, 18), (64, 10), (20, 16)], (120, 120, 120, 255), 1.5)
c.e(16, 12, 24, 20, OAK, w=1); c.e(60, 6, 68, 14, OAK, w=1)
c.save('WedgingBench')

# ------------------------------------------------------------------ the ropewalk
c = C()   # the ropemaker's great wheel at the top of the walk: a wheel on its frame driving a row of whirl hooks
c.l([(30, 122), (30, 24)], OAKD, 8); c.l([(30, 122), (60, 122)], OAKD, 6); c.l([(10, 122), (30, 100)], OAKD, 4)
c.e(6, 22, 66, 82, None, OAK, 7); c.e(12, 28, 60, 76, None, OAKD, 2)
for k in range(6):
    a = math.radians(k * 60)
    c.l([(36, 52), (36 + math.cos(a) * 28, 52 + math.sin(a) * 28)], OAK, 4)
c.e(30, 46, 42, 58, IRON); c.l([(36, 52), (52, 84)], IRON, 3)
c.r(86, 30, 104, 122, OAK); c.l([(78, 122), (112, 122)], OAKD, 5)
for y in (40, 56, 72):
    c.l([(36, 26), (95, y - 3)], HEMPD, 1.2); c.l([(36, 78), (95, y + 3)], HEMPD, 1.2)
    c.e(90, y - 5, 100, y + 5, IRON, w=1.5); c.l([(100, y), (118, y)], IRON, 2); c.l([(118, y), (118, y + 5)], IRON, 2)
c.save('RopeWheel')
c = C()   # the jack: a frame with three hooks on cranks, the strands hooked on, waiting to be twisted
c.l([(30, 124), (30, 24)], OAKD, 9); c.l([(98, 124), (98, 24)], OAKD, 9); c.r(22, 16, 106, 30, OAK)
c.r(34, 50, 94, 92, OAK, w=2)
for x in (46, 64, 82):
    c.e(x - 6, 62, x + 6, 74, IRON, w=1.5); c.l([(x, 74), (x, 100)], IRON, 3); c.l([(x, 100), (x + 6, 104)], IRON, 2)
    c.l([(x + 4, 104), (x + 18, 124)], ROPE, 3)
c.l([(94, 68), (112, 60)], IRON, 3); c.r(108, 54, 116, 64, OAK, w=1)
c.save('RopeJack')
c = C()   # a stake head: a post with a crossbar of pegs, the yarns of an unfinished rope lying over them
c.l([(64, 124), (64, 30)], OAKD, 10); c.r(10, 22, 118, 34, OAK)
for x in range(18, 116, 12): c.l([(x, 22), (x, 10)], OAKD, 3)
for i, x in enumerate(range(12, 118, 12)): c.l([(0, 18 + (i % 2)), (128, 18 + (i % 2))], ROPE if i % 2 else HEMP, 1.4)
c.save('RopeStake')
c = C()   # hanks of hemp hung over a rail, pale and stiff, a hackle board below with its iron teeth
c.l([(8, 20), (120, 20)], OAKD, 6); c.l([(14, 20), (14, 124)], OAKD, 5); c.l([(114, 20), (114, 124)], OAKD, 5)
for x in (24, 50, 76, 100):
    c.p([(x - 10, 22), (x + 10, 22), (x + 14, 84), (x + 6, 92), (x - 6, 92), (x - 14, 84)], HEMP, w=2)
    for k in (-6, 0, 6): c.l([(x + k, 26), (x + k * 1.6, 88)], HEMPD, 1)
c.r(28, 104, 100, 114, OAK);
for x in range(36, 96, 6): c.l([(x, 104), (x, 96)], IRON, 2)
c.save('HempHanks')
c = C()   # the tar copper: a great copper set in brick over a dead fire, the yarn winch over it, the tar gone cold
c.r(14, 52, 114, 122, BRICK, rad=2)
for y in (64, 78, 92, 106): c.l([(14, y), (114, y)], BRICKD, 1)
c.r(50, 96, 78, 122, (30, 28, 26, 255), rad=4)
c.e(18, 40, 110, 62, (178, 110, 64, 255)); c.e(26, 44, 102, 58, TAR, w=1)
c.l([(14, 44), (14, 6)], OAKD, 5); c.l([(114, 44), (114, 6)], OAKD, 5); c.l([(10, 10), (118, 10)], OAKD, 6)
c.e(54, 4, 74, 16, OAK); c.l([(64, 16), (64, 48)], ROPED, 3)
c.save('TarCopper')
c = C()   # the top and sledge: the grooved wooden cone that lays the strands into rope, on its weighted sledge
c.p([(6, 112), (122, 112), (114, 124), (14, 124)], OAKD); c.r(20, 92, 52, 112, (110, 110, 116, 255)); c.r(76, 92, 108, 112, (110, 110, 116, 255))
c.l([(64, 92), (64, 60)], OAKD, 6)
c.p([(40, 70), (88, 44), (100, 64), (52, 88)], OAK)
for k in (0.3, 0.55, 0.8): c.l([(40 + 48 * k, 70 - 26 * k), (52 + 48 * k, 88 - 24 * k)], OAKD, 2)
for dy in (-8, 0, 8): c.l([(96, 54 + dy), (128, 46 + dy)], ROPE, 3)
c.l([(46, 80), (0, 92)], ROPED, 6)
c.save('LayingSledge')
c = C()   # a coil of new hawser as big as a cart wheel, flaked down on the floor, a brown paper tag on it
for r in range(56, 8, -8):
    c.e(64 - r, 70 - r * 0.62, 64 + r, 70 + r * 0.62, ROPE if r % 16 else (170, 136, 86, 255), ROPED, 2)
c.l([(64, 70), (92, 104)], ROPE, 7); tag(c, 96, 100, 1.4)
c.save('HawserCoil')

# ------------------------------------------------------------------ the apiary
c = C()   # a lime tree: a tall grey trunk and a round crown of heart-shaped leaves
c.p([(56, 126), (58, 70), (52, 56), (64, 62), (76, 54), (70, 70), (72, 126)], BARK)
rng = random.Random(7)
c.e(8, 4, 120, 84, LEAFD, w=2)
for k in range(30):
    x, y = rng.uniform(16, 108), rng.uniform(10, 74)
    c.e(x - 8, y - 7, x + 8, y + 7, LEAF if k % 3 else (120, 160, 84, 255), w=1)
for k in range(6):
    x, y = rng.uniform(24, 100), rng.uniform(30, 70); c.e(x - 3, y - 3, x + 3, y + 3, (226, 220, 140, 255), w=0.5)
c.save('LimeTree')
c = C()   # a white wooden hive on its stand: tiered boxes, a gabled roof, a landing board at the entrance
c.l([(30, 104), (24, 126)], OAKD, 5); c.l([(98, 104), (104, 126)], OAKD, 5)
c.r(22, 96, 106, 106, OAK)
c.p([(26, 96), (102, 96), (98, 84), (30, 84)], WHITE); c.r(36, 90, 92, 94, (40, 36, 30, 255), w=0.5)
c.p([(28, 84), (100, 84), (94, 62), (34, 62)], WHITE); c.p([(30, 62), (98, 62), (94, 42), (34, 42)], WHITED)
c.p([(20, 44), (108, 44), (64, 10)], WHITE); c.l([(56, 26), (72, 26)], WHITED, 2)
c.p([(40, 96), (88, 96), (94, 102), (34, 102)], OAK, w=1.5)
c.save('BeeHive')
c = C()   # the smoker and the veil on a nail by the door: a straw hat with its net hanging, the smoker's bellows
c.e(60, 4, 68, 12, IRON, w=1)
c.l([(64, 8), (40, 26)], (120, 100, 70, 255), 1.5); c.l([(64, 8), (94, 40)], (120, 100, 70, 255), 1.5)
c.e(14, 22, 66, 34, (214, 190, 120, 255)); c.e(28, 14, 52, 28, (214, 190, 120, 255))
c.p([(16, 30), (64, 30), (70, 96), (10, 96)], (60, 60, 60, 120), w=1.5)
for x in range(16, 66, 6): c.l([(x, 30), (x - 2, 96)], (40, 40, 40, 160), 0.8)
c.r(80, 52, 106, 110, TINC, rad=3); c.p([(80, 52), (106, 52), (100, 38), (86, 38)], TINC); c.l([(92, 38), (88, 28)], TINC, 3)
c.p([(106, 60), (122, 66), (120, 104), (106, 108)], (120, 70, 44, 255))
c.save('VeilAndSmoker')
c = C()   # the honey extractor: a tin drum on three legs, its crank on top, its tap over a jar
c.l([(30, 96), (22, 126)], IRON, 5); c.l([(98, 96), (106, 126)], IRON, 5); c.l([(64, 100), (64, 126)], IRON, 5)
c.r(24, 30, 104, 100, TINC, rad=6); c.e(24, 22, 104, 38, (210, 214, 218, 255))
for y in (50, 72): c.l([(24, y), (104, y)], (160, 166, 172, 255), 2)
c.l([(64, 30), (64, 8)], IRON, 4); c.l([(64, 8), (90, 8)], IRON, 4); c.l([(90, 8), (90, 18)], IRON, 4)
c.r(98, 86, 112, 92, IRON, w=1); c.r(96, 98, 120, 124, (240, 200, 120, 200), rad=2); c.r(98, 106, 118, 122, HONEY, w=0, rad=2)
c.save('HoneyExtractor')
c = C()   # a rack of honey frames: the wooden frames of comb hung side by side, some capped, some empty
c.r(8, 18, 120, 26, OAKD); c.l([(14, 26), (14, 124)], OAKD, 5); c.l([(114, 26), (114, 124)], OAKD, 5)
for i, x in enumerate(range(20, 108, 15)):
    c.r(x, 26, x + 12, 110, OAK, w=1.5); c.r(x + 2, 32, x + 10, 104, HONEY if i % 3 else (200, 180, 120, 255), w=0.8)
    for y in range(36, 102, 8): c.l([(x + 2, y), (x + 10, y)], (190, 130, 30, 255), 0.7)
c.save('HoneyFrames')

# ------------------------------------------------------------------ the canal lock
c = CC(48, 220)   # a narrowboat, top-down: long and narrow, the painted cabin aft, her load under a sheet forward
c.p([(24, 2), (38, 18), (44, 40), (44, 200), (38, 214), (10, 214), (4, 200), (4, 40), (10, 18)], GREENP, w=2)
c.p([(24, 8), (36, 22), (40, 40), (40, 196), (8, 196), (8, 40), (12, 22)], (80, 60, 44, 255), w=1)
c.r(9, 34, 39, 140, (60, 66, 60, 255), w=1.5)                            # the sheet over her load
for y in range(42, 140, 14): c.l([(9, y), (39, y + 4)], (40, 44, 40, 255), 1)
c.r(7, 146, 41, 200, REDP, w=1.5); c.r(11, 152, 37, 194, (200, 60, 50, 255), w=1)   # the cabin roof
c.e(14, 160, 34, 178, YEL, w=1); c.e(19, 165, 29, 173, BLUEP, w=0.5)                  # a rose painted on it
c.r(20, 182, 28, 190, IRON, w=0.5)                                                      # the chimney
c.l([(24, 200), (24, 218)], OAKD, 3)                                                     # the tiller
c.l([(4, 100), (4, 160)], YEL, 1.5); c.l([(44, 100), (44, 160)], YEL, 1.5)
c.save('Narrowboat')
c = C()   # paddle gear: an iron post with its rack and pinion, the ratchet catch down, the windlass spindle bare
c.r(44, 104, 84, 124, (110, 110, 114, 255)); c.r(50, 20, 78, 106, IRON, rad=2)
c.r(56, 4, 72, 34, (40, 40, 44, 255));
for y in range(8, 34, 5): c.l([(56, y), (60, y)], (140, 140, 146, 255), 1.5)
c.e(70, 40, 98, 68, IRON, w=2); c.e(80, 50, 88, 58, (140, 140, 146, 255), w=1); c.r(96, 50, 112, 58, (140, 140, 146, 255), w=1)
c.l([(56, 70), (30, 60)], IRON, 4); c.e(24, 56, 34, 66, IRON, w=1)
c.save('PaddleGear')
c = C()   # the lock-keeper's sill: the ledger open on the window sill, the windlass on its hook beside the frame
c.r(20, 6, 108, 70, (60, 80, 96, 255)); c.r(26, 12, 108, 64, (90, 118, 136, 255), w=2); c.l([(64, 12), (64, 64)], WHITE, 3); c.l([(26, 38), (102, 38)], WHITE, 3)
c.r(12, 70, 116, 80, WHITE)
c.p([(34, 70), (62, 64), (64, 72), (36, 76)], PAPER, w=1.2); c.p([(64, 72), (66, 64), (94, 70), (92, 76)], PAPER, w=1.2)
for k in range(3): c.l([(40 + k * 2, 70 - k * 1.2), (58, 67 - k * 1.2)], (80, 80, 90, 255), 0.6)
c.r(18, 80, 110, 124, (200, 190, 170, 255))
c.e(4, 20, 10, 26, IRON, w=1); c.l([(7, 24), (7, 74)], IRON, 4); c.l([(7, 74), (16, 74)], IRON, 4); c.l([(7, 30), (16, 30)], IRON, 4)
c.save('LockSill')
