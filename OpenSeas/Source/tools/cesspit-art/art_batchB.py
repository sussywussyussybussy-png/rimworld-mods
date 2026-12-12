# Batch B furniture: greenhouse, photographer's studio, roller rink, chemist's shop, tailor's shop.
#   python art_batchB.py "<...>/Source/staged/files/Textures/OpenSeas/Cesspit/Features"
import math, random
from furniture_base import *
BRASS = (200, 164, 76, 255); BRASSD = (150, 118, 50, 255); BRASSL = (232, 204, 120, 255); IRON = (60, 62, 68, 255)
OAK = (168, 120, 74, 255); OAKL = (196, 150, 98, 255); DARK = (74, 50, 36, 255); DARKL = (100, 70, 50, 255)
PAPER = (226, 220, 200, 255); PORC = (236, 234, 226, 255); GOLD = (214, 176, 70, 255)
GLASS = (120, 180, 140, 150); GLASSD = (70, 130, 96, 200); TERRA = (186, 98, 62, 255); TERRAD = (140, 70, 44, 255)
LEAF = (70, 130, 60, 255); LEAFD = (46, 96, 44, 255); LEAFL = (110, 170, 80, 255); CANE = (190, 160, 100, 255)
VELVET = (130, 30, 50, 255); VELVETD = (90, 20, 36, 255); BLACK = (34, 32, 34, 255); CLOTHS = [(90, 96, 120, 255), (120, 84, 70, 255), (80, 100, 80, 255), (150, 140, 120, 255), (60, 60, 70, 255), (140, 110, 90, 255), (110, 70, 90, 255)]
MAPLE = (214, 186, 140, 255); MAPLED = (176, 146, 102, 255)

def jar(c, x, y, w, h, col, stop=(140, 100, 70, 255)):
    c.r(x, y + 3, x + w, y + h, col, w=1.2, rad=2); c.r(x + w * 0.25, y, x + w * 0.75, y + 4, stop, w=1)

# ---------------------------------------------------------------- the greenhouse
c = C()   # greenhouse pane: a square of green glass in white glazing bars, a crack across one corner
c.r(6, 6, 122, 122, GLASS, ol=(230, 236, 230, 255), w=5)
c.l([(64, 6), (64, 122)], (230, 236, 230, 255), 4); c.l([(6, 64), (122, 64)], (230, 236, 230, 255), 4)
for (x, y) in ((10, 10), (68, 68)): c.p([(x, y), (x + 40, y), (x, y + 40)], (190, 230, 200, 70), ol=None)
c.l([(76, 70), (92, 88), (88, 104), (110, 118)], (240, 250, 240, 255), 1.5); c.l([(92, 88), (114, 84)], (240, 250, 240, 255), 1.2)
c.save('GlassPane')
c = C()   # bean canes: a wigwam of canes tied at the top, bean vines climbing, pods hanging
for x in (20, 46, 82, 108): c.l([(x, 124), (64, 10)], CANE, 4)
rng = random.Random(2)
for k in range(46):
    t = rng.uniform(0.15, 1.0); x0 = rng.choice((20, 46, 82, 108)); x = x0 + (64 - x0) * (1 - t); y = 124 - 114 * (1 - t)
    c.e(x - 7, y - 5, x + 7, y + 5, rng.choice((LEAF, LEAFD, LEAFL)), w=1)
for k in range(12):
    x, y = rng.uniform(28, 100), rng.uniform(50, 118); c.l([(x, y), (x + 2, y + 14)], (130, 180, 80, 255), 3)
c.l([(56, 16), (72, 16)], (200, 190, 170, 255), 3)
c.save('BeanCanes')
c = C()   # tomato vines: on two canes, heavy with fruit, some red, mostly green
for x in (40, 88): c.l([(x, 124), (x, 8)], CANE, 4)
rng = random.Random(5)
for k in range(40):
    x = rng.choice((40, 88)) + rng.uniform(-22, 22); y = rng.uniform(14, 118)
    c.e(x - 8, y - 6, x + 8, y + 6, rng.choice((LEAF, LEAFD, LEAFL)), w=1)
for k in range(16):
    x = rng.choice((40, 88)) + rng.uniform(-18, 18); y = rng.uniform(30, 110); r = rng.uniform(4, 7)
    c.e(x - r, y - r, x + r, y + r, rng.choice(((200, 50, 40, 255), (210, 90, 40, 255), (120, 170, 70, 255), (120, 170, 70, 255))), w=1.2)
c.save('TomatoVines')
c = C()   # water butt: a wooden barrel with iron hoops, a tap and a dipper
c.r(28, 20, 100, 118, OAK, rad=10); c.l([(28, 44), (100, 44)], IRON, 4); c.l([(28, 94), (100, 94)], IRON, 4)
for x in (44, 60, 76, 90): c.l([(x, 22), (x, 116)], (140, 100, 62, 255), 1.5)
c.e(28, 10, 100, 34, (60, 110, 90, 255)); c.e(38, 14, 90, 30, (80, 140, 110, 255), ol=None)
c.r(98, 96, 112, 102, BRASS, w=1.5); c.l([(70, 22), (82, 2)], DARK, 3); c.e(62, 16, 76, 26, TIN, w=1.5)
c.save('WaterButt')
c = C()   # wheelbarrow: a wooden barrow with an iron wheel, a fork across it, half full of soil
c.p([(18, 50), (96, 50), (88, 92), (30, 92)], OAK); c.p([(24, 56), (90, 56), (84, 70), (30, 70)], (90, 66, 46, 255), w=1.5)
c.e(92, 72, 122, 102, IRON); c.e(100, 80, 114, 94, STEELD, w=1.5)
c.l([(18, 50), (2, 36)], WOODD, 5); c.l([(30, 92), (24, 118)], WOODD, 4); c.l([(80, 92), (84, 112)], WOODD, 4)
c.l([(14, 44), (108, 30)], (120, 120, 120, 255), 3); c.l([(104, 30), (122, 24)], (120, 120, 120, 255), 2)
c.save('Wheelbarrow')

# ---------------------------------------------------------------- the photographer's studio
def backdrop(name, paint):
    c = C()   # a painted backdrop on its roller, hung against the wall, its canvas gone soft and wavy (5 cells wide)
    c.r(2, 30, 126, 96, (200, 196, 180, 255), w=2)
    paint(c)
    c.r(2, 30, 126, 96, None, ol=(120, 116, 104, 255), w=2)   # the canvas edge, over the paint
    c.r(0, 24, 128, 32, DARK, w=1.5, rad=2); c.e(0, 22, 6, 34, BRASS, w=1); c.e(122, 22, 128, 34, BRASS, w=1)
    c.save(name)
def bal(c):
    c.r(4, 32, 124, 66, (170, 190, 200, 255), ol=None); c.r(4, 66, 124, 94, (210, 200, 180, 255), ol=None)
    c.r(4, 62, 124, 68, (232, 226, 210, 255), w=1); c.r(4, 86, 124, 92, (232, 226, 210, 255), w=1)
    for x in range(10, 124, 10): c.e(x - 3, 68, x + 3, 86, (232, 226, 210, 255), w=1)
    c.e(96, 40, 116, 60, (230, 230, 210, 255), ol=None)
backdrop('BackdropBalustrade', bal)
def gar(c):
    c.r(4, 32, 124, 60, (180, 200, 190, 255), ol=None); c.r(4, 60, 124, 94, (110, 140, 90, 255), ol=None)
    for x in (14, 40, 100): c.e(x - 12, 36, x + 12, 66, (70, 110, 70, 255), ol=None); c.l([(x, 60), (x, 74)], DARK, 3)
    c.p([(56, 94), (72, 94), (68, 62), (60, 62)], (190, 180, 150, 255), ol=None)
    for x in (24, 82, 116): c.e(x - 3, 78, x + 3, 84, (220, 120, 140, 255), ol=None)
backdrop('BackdropGarden', gar)
def sea(c):
    c.r(4, 32, 124, 64, (190, 200, 214, 255), ol=None); c.r(4, 64, 124, 94, (90, 120, 150, 255), ol=None)
    for y in (70, 78, 86): c.l([(4, y), (30, y - 2), (60, y + 1), (90, y - 2), (124, y)], (200, 214, 226, 255), 1.5)
    c.p([(70, 62), (90, 62), (86, 66), (74, 66)], DARK, ol=None); c.l([(80, 62), (80, 42)], DARK, 1.5); c.p([(81, 44), (81, 60), (92, 60)], (240, 236, 220, 255), ol=None)
    c.e(20, 38, 34, 52, (240, 230, 200, 255), ol=None)
backdrop('BackdropSea', sea)
c = C()   # velvet chair: a carved gilt chair upholstered in red velvet, the nap worn where hundreds sat still
c.r(30, 14, 98, 70, VELVET, rad=8); c.r(38, 20, 90, 62, VELVETD, w=1.5, rad=6)
c.l([(30, 14), (98, 14)], GOLD, 5); c.e(24, 6, 38, 20, GOLD, w=1.5); c.e(90, 6, 104, 20, GOLD, w=1.5)
c.r(22, 66, 106, 96, VELVET, rad=6); c.l([(22, 66), (106, 66)], GOLD, 3)
c.l([(28, 96), (24, 122)], GOLD, 5); c.l([(100, 96), (104, 122)], GOLD, 5); c.l([(22, 72), (16, 90)], GOLD, 4); c.l([(106, 72), (112, 90)], GOLD, 4)
c.save('VelvetChair')
c = C()   # framed photographs: a cluster of oval and square frames, sepia faces looking out
rng = random.Random(9)
for (x, y, w, h, ov) in ((8, 10, 40, 50, True), (54, 6, 34, 40, False), (94, 14, 28, 36, True), (14, 66, 34, 40, False), (56, 54, 38, 52, True), (98, 58, 24, 30, False), (98, 94, 24, 28, False), (16, 110, 26, 14, False)):
    (c.e if ov else c.r)(x, y, x + w, y + h, rng.choice((DARK, GOLD, BLACK, OAK)), w=2)
    (c.e if ov else c.r)(x + 4, y + 4, x + w - 4, y + h - 4, (196, 170, 130, 255), w=1)
    fx, fy = x + w / 2, y + h * 0.45; r = min(w, h) * 0.16
    c.e(fx - r, fy - r * 1.2, fx + r, fy + r * 1.2, (150, 120, 90, 255), ol=None); c.p([(fx - r * 2, y + h - 5), (fx + r * 2, y + h - 5), (fx + r, fy + r), (fx - r, fy + r)], (110, 84, 60, 255), ol=None)
c.save('PhotoFrames')
c = C()   # flash stand: a tripod with a tray of magnesium powder held up on a rod, the tray black with old flashes
for (x, y) in ((22, 124), (64, 112), (106, 124)): c.l([(64, 58), (x, y)], DARK, 4)
c.l([(64, 58), (64, 22)], STEELD, 4); c.p([(28, 22), (100, 22), (94, 10), (34, 10)], (90, 90, 92, 255)); c.l([(36, 14), (92, 14)], (240, 240, 236, 255), 2)
c.r(70, 34, 84, 40, BRASS, w=1); c.e(58, 52, 70, 64, BRASS, w=1)
c.save('FlashStand')
c = C()   # developing trays: three enamel trays on a bench under the red safelight, a print floating in each
c.r(6, 60, 122, 80, DARKL); c.l([(14, 80), (14, 120)], DARK, 6); c.l([(114, 80), (114, 120)], DARK, 6)
for k, col in enumerate(((236, 236, 230, 255), (236, 236, 230, 255), (236, 236, 230, 255))):
    x = 10 + k * 38; c.r(x, 40, x + 34, 66, col, w=2, rad=2); c.r(x + 4, 44, x + 30, 62, (60, 40, 40, 255), w=1); c.r(x + 9, 47, x + 25, 59, (200, 180, 150, 255), w=1)
c.l([(64, 2), (64, 14)], IRON, 2); c.e(52, 12, 76, 30, (210, 40, 30, 255)); c.e(58, 16, 70, 24, (255, 110, 90, 255), ol=None)
c.save('DevelopingTrays')
c = C()   # retouching desk: a sloping glass desk lit from below, a negative on it, a fine brush and a magnifier on a stalk
c.p([(10, 52), (118, 52), (112, 94), (16, 94)], DARK); c.p([(26, 58), (102, 58), (98, 88), (30, 88)], (240, 236, 206, 255), w=1.5)
c.r(46, 62, 82, 84, (70, 76, 80, 255), w=1); c.e(56, 66, 72, 80, (170, 176, 180, 255), ol=None)
c.l([(20, 94), (20, 122)], DARK, 5); c.l([(108, 94), (108, 122)], DARK, 5)
c.l([(108, 52), (108, 20), (84, 14)], BRASS, 3); c.e(70, 6, 94, 26, (200, 220, 230, 150), ol=BRASS, w=2.5)
c.l([(30, 48), (54, 40)], DARK, 2)
c.save('RetouchingDesk')

# ---------------------------------------------------------------- the roller rink
c = C()   # rink rail: a short length of the low rail round the rink, its top worn smooth and pale by hands
c.e(20, 20, 108, 108, OAK); c.e(32, 32, 96, 96, OAKL, ol=None); c.e(44, 40, 84, 62, (226, 196, 150, 255), ol=None)
c.save('RinkRail')
c = C()   # mirrorball: hanging dark, every little square of mirror dull, a few still catching something
c.l([(64, 0), (64, 22)], IRON, 2)
c.e(24, 22, 104, 102, (110, 116, 126, 255))
rng = random.Random(3)
for y in range(26, 100, 8):
    for x in range(26, 104, 8):
        if (x + 4 - 64) ** 2 + (y + 4 - 62) ** 2 < 38 ** 2: c.r(x, y, x + 7, y + 7, rng.choice(((90, 96, 106, 255), (130, 136, 146, 255), (100, 106, 116, 255), (200, 210, 230, 255) if rng.random() < 0.12 else (110, 116, 126, 255))), ol=(60, 64, 70, 255), w=0.6)
c.save('HangingMirrorball')
c = C()   # skate rack: wooden pigeonholes, a pair of old roller skates in each, laces trailing
c.r(6, 8, 122, 122, OAK, rad=2)
rng = random.Random(4)
for i in range(4):
    for j in range(3):
        x, y = 12 + j * 37, 14 + i * 27; c.r(x, y, x + 33, y + 23, (80, 56, 40, 255), w=1.5)
        if rng.random() < 0.85:
            col = rng.choice(((170, 110, 70, 255), (220, 210, 190, 255), (90, 60, 50, 255)))
            c.r(x + 3, y + 6, x + 15, y + 16, col, w=1); c.r(x + 17, y + 6, x + 29, y + 16, col, w=1)
            for k in (5, 11, 19, 25): c.e(x + k - 2, y + 15, x + k + 2, y + 20, IRON, w=0.6)
            c.l([(x + 9, y + 16), (x + 7, y + 26)], (230, 226, 210, 255), 1)
c.save('SkateRack')
c = C()   # rink organ: a band organ against the wall, its pipes full of sea, little drummers and bells on its front (3x2)
c.r(8, 40, 120, 96, (120, 40, 50, 255), rad=3); c.r(8, 30, 120, 42, GOLD, rad=2)
for k in range(13): x = 14 + k * 8; c.r(x, 46 + abs(k - 6) * 2, x + 6, 82, (220, 200, 140, 255), w=1, rad=2)
c.e(14, 80, 30, 96, (200, 60, 60, 255), w=1.5); c.e(98, 80, 114, 96, (200, 60, 60, 255), w=1.5); c.e(56, 84, 72, 96, BRASS, w=1.5)
c.p([(52, 30), (64, 16), (76, 30)], GOLD); c.l([(10, 96), (10, 112)], DARK, 4); c.l([(118, 96), (118, 112)], DARK, 4)
c.save('RinkOrgan')

# ---------------------------------------------------------------- the chemist's shop
c = C()   # apothecary drawers: little wooden drawers to the ceiling, each with a porcelain label in faded gold
c.r(8, 4, 120, 124, DARK, rad=2)
for i in range(9):
    for j in range(5):
        x, y = 12 + j * 21.4, 8 + i * 12.8; c.r(x, y, x + 19, y + 11, DARKL, w=1); c.r(x + 4, y + 2, x + 15, y + 6, PORC, w=0.6); c.l([(x + 6, y + 4), (x + 13, y + 4)], GOLD, 0.8); c.e(x + 8, y + 7, x + 11, y + 10, BRASS, w=0.5)
c.save('ApothecaryDrawers')
def carboy(name, col):
    c = C()   # a great glass carboy of coloured water on a turned stand, still throwing its light
    c.r(46, 100, 82, 122, DARK, rad=3); c.r(52, 96, 76, 102, BRASS, w=1)
    c.e(26, 30, 102, 100, (col[0], col[1], col[2], 200), ol=(40, 40, 50, 255), w=2.5); c.r(52, 8, 76, 34, (col[0], col[1], col[2], 200), ol=(40, 40, 50, 255), w=2.5)
    c.e(48, 2, 80, 12, (220, 220, 230, 255), w=1.5); c.e(38, 40, 58, 70, (255, 255, 255, 90), ol=None)
    c.save(name)
carboy('CarboyRed', (210, 40, 50)); carboy('CarboyGreen', (40, 170, 90)); carboy('CarboyBlue', (50, 90, 210))
c = C()   # weighing machine: a brass machine you stand on, a great round dial, YOUR WEIGHT AND YOUR FORTUNE
c.r(30, 92, 98, 120, (60, 90, 70, 255), rad=3); c.r(36, 94, 92, 110, (140, 140, 130, 255), w=1)
c.r(54, 40, 74, 94, (60, 90, 70, 255)); c.e(30, 6, 98, 70, BRASS); c.e(38, 14, 90, 62, PORC, w=1.5)
for k in range(12): a = k * math.pi / 6; c.l([(64 + math.cos(a) * 20, 38 + math.sin(a) * 20), (64 + math.cos(a) * 24, 38 + math.sin(a) * 24)], BLACK, 1)
c.l([(64, 38), (78, 26)], (180, 40, 40, 255), 2); c.r(58, 74, 70, 80, BRASSL, w=1)
c.save('WeighingMachine')
c = C()   # jar shelf: rows of stoppered jars of things nobody can name
c.r(6, 6, 122, 122, DARKL, rad=2)
rng = random.Random(8)
for i in range(4):
    y = 12 + i * 28; c.l([(8, y + 24), (120, y + 24)], DARK, 3)
    x = 12
    while x < 112:
        w = rng.uniform(10, 16); jar(c, x, y + rng.uniform(0, 6), w, 18, rng.choice(((200, 190, 120, 200), (150, 180, 160, 200), (180, 130, 100, 200), (220, 220, 210, 200), (120, 90, 140, 200)))); x += w + 3
c.save('JarShelf')
c = C()   # retort bench: glass retorts and flasks on stands, a spirit lamp under one, tubes running to a jar
c.r(6, 70, 122, 86, DARKL); c.l([(14, 86), (14, 122)], DARK, 6); c.l([(114, 86), (114, 122)], DARK, 6)
c.e(12, 30, 52, 70, (180, 220, 200, 170), ol=(40, 50, 50, 255), w=2); c.l([(44, 36), (80, 18), (96, 40)], (180, 220, 200, 255), 3)
c.r(88, 40, 110, 70, (200, 160, 90, 180), w=2, rad=3); c.l([(24, 70), (24, 62)], BRASS, 4); c.e(26, 60, 34, 66, (255, 170, 60, 255), ol=None)
c.e(58, 46, 78, 70, (120, 200, 120, 170), ol=(40, 50, 50, 255), w=2); c.r(64, 34, 72, 48, (120, 200, 120, 170), w=1.5)
c.save('RetortBench')

# ---------------------------------------------------------------- the tailor's shop
c = C()   # bolts of cloth stacked to the ceiling on deep shelves, every colour gone grey with the water
c.r(6, 4, 122, 124, OAK, rad=2)
rng = random.Random(6)
for i in range(6):
    y = 8 + i * 19.5; c.l([(8, y + 18), (120, y + 18)], (110, 78, 50, 255), 2.5)
    for j in range(4): x = 11 + j * 27.5; col = rng.choice(CLOTHS); c.r(x, y + 2, x + 25, y + 17, col, w=1, rad=3); c.l([(x + 4, y + 4), (x + 4, y + 15)], (255, 255, 255, 50), 2)
c.save('ClothBolts')
c = C()   # a tailor's dummy in a half-finished suit, the tacking still in in white thread, one sleeve pinned on
c.l([(64, 100), (64, 122)], DARK, 5); c.l([(44, 124), (84, 124)], DARK, 5)
c.p([(36, 26), (92, 26), (86, 64), (82, 100), (46, 100), (42, 64)], (210, 190, 150, 255))
c.p([(36, 26), (64, 30), (60, 100), (46, 100), (42, 64)], (70, 76, 96, 255)); c.p([(64, 30), (70, 26), (76, 60), (64, 64)], (70, 76, 96, 255))
c.e(52, 8, 76, 30, (210, 190, 150, 255)); c.r(58, 4, 70, 10, DARK, w=1)
for y in range(36, 98, 8): c.l([(62, y), (62, y + 4)], (240, 240, 240, 255), 1.5)
c.l([(40, 30), (26, 70)], (70, 76, 96, 255), 10); c.l([(30, 40), (34, 64)], (240, 240, 240, 255), 1)
c.e(86, 36, 92, 42, (200, 200, 210, 255), w=0.8)
c.save('HalfSuitDummy')
c = C()   # tape measures hanging from a row of hooks, yellow and white, one fallen to the floor in a coil
c.r(10, 10, 118, 20, DARKL, rad=2)
for k, x in enumerate((22, 48, 74, 100)):
    c.e(x - 3, 16, x + 3, 24, BRASS, w=0.8); col = (232, 206, 90, 255) if k % 2 == 0 else (236, 234, 220, 255)
    ln = 60 + k * 9; c.l([(x - 3, 22), (x - 5, 22 + ln)], col, 5); c.l([(x + 3, 22), (x + 4, 22 + ln * 0.8)], col, 5)
    for y in range(28, int(22 + ln), 6): c.l([(x - 7, y), (x - 3, y)], BLACK, 0.6)
c.e(30, 100, 60, 124, (232, 206, 90, 255), w=1.5); c.e(38, 106, 52, 118, (200, 176, 70, 255), w=1)
c.save('TapeMeasures')
c = C()   # sewing machine: black and gold, on a treadle table, a garment half through it
c.r(10, 66, 118, 80, OAK, rad=2); c.l([(18, 80), (18, 122)], IRON, 4); c.l([(110, 80), (110, 122)], IRON, 4)
c.e(48, 98, 80, 122, IRON, w=2); c.l([(18, 112), (110, 112)], IRON, 3)
c.p([(30, 66), (30, 30), (94, 30), (98, 44), (90, 44), (90, 66)], BLACK); c.l([(36, 36), (84, 36)], GOLD, 2); c.e(94, 34, 110, 52, (60, 60, 64, 255), w=1.5)
c.l([(40, 44), (40, 66)], STEELD, 3); c.p([(26, 62), (70, 58), (76, 74), (30, 76)], (90, 100, 130, 255), w=1.5)
c.l([(72, 26), (72, 14)], (200, 60, 60, 255), 4)
c.save('SewingMachine')
c = C()   # fitting-room curtain: heavy green velvet on brass rings, drawn half across
c.l([(2, 10), (126, 10)], BRASS, 4)
for k in range(5): x = 10 + k * 18; c.e(x - 4, 6, x + 4, 14, BRASS, w=1)
c.p([(6, 12), (92, 12), (84, 124), (8, 124)], (50, 90, 70, 255))
for x in (22, 40, 58, 74): c.l([(x, 14), (x - 2, 122)], (34, 66, 50, 255), 3)
c.save('FittingCurtain')
c = C()   # three-way mirror: three tall gilt-framed glasses hinged together, angled in
c.p([(4, 26), (34, 20), (34, 116), (4, 108)], GOLD); c.p([(10, 32), (30, 28), (30, 108), (10, 102)], (170, 190, 200, 255), w=1)
c.r(40, 14, 88, 116, GOLD); c.r(46, 20, 82, 110, (180, 200, 210, 255), w=1)
c.p([(94, 20), (124, 26), (124, 108), (94, 116)], GOLD); c.p([(98, 28), (118, 32), (118, 102), (98, 108)], (170, 190, 200, 255), w=1)
c.l([(52, 30), (60, 46)], (255, 255, 255, 120), 3); c.l([(14, 40), (20, 52)], (255, 255, 255, 100), 2)
c.save('ThreeWayMirror')

# ---------------------------------------------------------------- shared by batch B's shops
c = C()   # bentwood chair: a customer's chair of steamed beech, its cane seat sagging
c.e(34, 8, 94, 60, None, ol=DARK, w=5); c.l([(40, 46), (88, 46)], DARK, 3)
c.e(28, 56, 100, 84, (196, 170, 110, 255), ol=DARK, w=4)
for x0, x1 in ((36, 30), (92, 98), (50, 48), (78, 80)): c.l([(x0, 76), (x1, 124)], DARK, 4)
c.e(36, 100, 92, 110, None, ol=DARK, w=2.5)
c.save('BentwoodChair')
c = C()   # rink table: a little round table by the snack bar, two mugs of cocoa gone cold, a skate key
c.e(22, 30, 106, 74, (200, 200, 196, 255), w=3); c.l([(64, 74), (64, 116)], IRON, 5); c.e(40, 110, 88, 122, IRON, w=1)
for x in (44, 74): c.r(x, 40, x + 12, 56, (220, 90, 80, 255), w=1.5, rad=2); c.e(x + 1, 38, x + 11, 44, (110, 70, 50, 255), w=1)
c.l([(84, 62), (96, 58)], STEELD, 2)
c.save('RinkTable')
c = C()   # garden tools: spades, forks, a rake and a hoe hung on their nails along a board, a ball of string on a nail
c.r(4, 12, 124, 24, OAK, rad=2)
for k, x in enumerate((16, 38, 60, 82, 104)):
    c.l([(x, 16), (x, 92)], (160, 120, 80, 255), 4); c.e(x - 2, 14, x + 2, 20, IRON, w=0.8)
    if k % 3 == 0: c.p([(x - 10, 92), (x + 10, 92), (x + 8, 118), (x - 8, 118)], STEELD)
    elif k % 3 == 1:
        for d in (-8, -3, 3, 8): c.l([(x + d, 92), (x + d, 118)], STEELD, 2.5)
        c.l([(x - 9, 92), (x + 9, 92)], STEELD, 3)
    else:
        c.l([(x - 14, 94), (x + 14, 94)], STEELD, 4)
        for d in range(-12, 14, 4): c.l([(x + d, 94), (x + d, 102)], STEELD, 1.5)
c.e(112, 28, 124, 40, (200, 180, 120, 255), w=1)
c.save('GardenTools')
c = C()   # cheval glass: a tall swing mirror on its mahogany stand
c.l([(20, 30), (20, 122)], DARK, 6); c.l([(108, 30), (108, 122)], DARK, 6); c.l([(8, 122), (32, 122)], DARK, 5); c.l([(96, 122), (120, 122)], DARK, 5)
c.e(26, 6, 102, 116, DARKL, w=3); c.e(32, 12, 96, 110, (170, 190, 196, 255), w=1)
c.l([(50, 30), (60, 52)], (255, 255, 255, 140), 3)
c.save('ChevalGlass')
c = C()   # costume rail: clothes for sitters on a rail: a sailor suit, a christening gown, a soldier's tunic, a fur tippet
c.l([(6, 14), (122, 14)], BRASS, 4); c.l([(12, 14), (12, 124)], BRASS, 3); c.l([(116, 14), (116, 124)], BRASS, 3)
for x, col, ln in ((26, (40, 60, 120, 255), 60), (48, (246, 244, 236, 255), 96), (72, (170, 40, 40, 255), 64), (94, (140, 110, 80, 255), 40)):
    c.l([(x, 14), (x, 22)], IRON, 1.5); c.p([(x - 10, 22), (x + 10, 22), (x + 12, 22 + ln), (x - 12, 22 + ln)], col)
c.l([(18, 36), (34, 36)], (240, 240, 240, 255), 2); c.l([(66, 30), (66, 70)], GOLD, 2); c.l([(78, 30), (78, 70)], GOLD, 2)
c.save('CostumeRail')
print('done')
