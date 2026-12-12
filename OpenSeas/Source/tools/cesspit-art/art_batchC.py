# Batch C furniture: the bandstand (a park), the waxworks, the pawnshop, the weather station, the motor garage.
#   python art_batchC.py "<...>/Source/staged/files/Textures/OpenSeas/Cesspit/Features"
import math, random
from furniture_base import *
BRASS = (200, 164, 76, 255); BRASSD = (150, 118, 50, 255); BRASSL = (232, 204, 120, 255); IRON = (60, 62, 68, 255); IRONL = (96, 100, 108, 255)
GREEN = (60, 110, 80, 255); DGREEN = (40, 80, 56, 255); RED = (180, 50, 50, 255); DRED = (120, 30, 40, 255); VELVET = (140, 24, 48, 255)
PAPER = (226, 220, 200, 255); TAG = (190, 150, 100, 255); WHITE = (236, 238, 236, 255); WAX = (236, 214, 184, 255); WAXD = (206, 176, 140, 255)
STRIPE = [(236, 236, 230, 255), (60, 110, 170, 255)]; RUBBER = (40, 40, 44, 255); OIL = (70, 60, 40, 255)

def tag(c, x, y):
    c.r(x, y, x + 9, y + 6, TAG, w=1); c.l([(x, y + 3), (x - 5, y - 2)], (120, 100, 80, 255), 1)

# ---------------------------------------------------------------- the park and its bandstand
c = C()   # deckchair: a striped canvas sling on a folding wooden frame
c.l([(24, 122), (38, 24)], WOODD, 6); c.l([(104, 122), (90, 24)], WOODD, 6)
c.l([(18, 96), (110, 96)], WOOD, 6)
for i in range(6):
    x0 = 36 + i * 9.4
    c.p([(x0, 26), (x0 + 9.4, 26), (x0 + 11, 92), (x0 - 1.6, 92)], STRIPE[i % 2] if i % 2 else (200, 60, 60, 255), w=0)
c.p([(36, 26), (92, 26), (102, 92), (26, 92)], None, w=3)
c.l([(14, 72), (30, 76)], WOODD, 5); c.l([(114, 72), (98, 76)], WOODD, 5)
c.save('Deckchair')
c = C()   # music stand with its sheet music still clipped on
c.l([(64, 66), (64, 116)], IRON, 4); c.l([(64, 116), (40, 126)], IRON, 4); c.l([(64, 116), (88, 126)], IRON, 4); c.l([(64, 116), (64, 126)], IRON, 4)
c.p([(26, 16), (102, 16), (106, 66), (22, 66)], IRONL)
c.p([(32, 10), (72, 12), (70, 60), (30, 58)], PAPER, w=1.5); c.p([(70, 14), (100, 8), (102, 56), (70, 60)], (214, 208, 188, 255), w=1.5)
for k in range(5):
    y = 20 + k * 8
    c.l([(36, y), (66, y + 1)], (90, 90, 90, 255), 1); c.l([(74, y), (98, y - 3)], (90, 90, 90, 255), 1)
    c.e(40 + k * 5, y - 2, 44 + k * 5, y + 2, (40, 40, 40, 255), w=0)
c.r(58, 6, 70, 14, BRASS, w=1.5)
c.save('MusicStand')
c = C()   # rowing boat: a little clinker-built park boat, oars shipped
c.p([(64, 4), (100, 30), (104, 96), (88, 124), (40, 124), (24, 96), (28, 30)], (170, 120, 80, 255))
c.p([(64, 14), (92, 34), (94, 94), (82, 114), (46, 114), (34, 94), (36, 34)], (130, 90, 58, 255), w=1.5)
for y in (50, 80, 104): c.r(36, y, 92, y + 8, WOOD, w=1.5)
c.l([(40, 40), (88, 118)], (200, 170, 120, 255), 4); c.l([(88, 40), (40, 118)], (200, 170, 120, 255), 4)
c.p([(70, 18), (86, 30), (80, 34)], WHITE, w=1)
c.save('RowingBoat')
c = C()   # lawn mower: a push mower, its grass box full, left halfway down a stripe
c.l([(64, 70), (40, 10)], IRON, 4); c.l([(64, 70), (88, 10)], IRON, 4); c.l([(34, 10), (94, 10)], WOODD, 7)
c.r(22, 66, 106, 104, (70, 120, 70, 255), rad=4); c.r(28, 72, 100, 98, (100, 150, 90, 255), w=1.5)
c.e(10, 80, 34, 120, IRON); c.e(16, 88, 28, 112, IRONL, w=1.5); c.e(94, 80, 118, 120, IRON); c.e(100, 88, 112, 112, IRONL, w=1.5)
c.r(30, 104, 98, 122, (60, 120, 60, 255), rad=3)
for x in range(34, 96, 6): c.l([(x, 106), (x + 3, 120)], (40, 90, 40, 255), 1.5)
c.save('LawnMower')
c = C()   # stone urn of flowers gone to weed
c.r(44, 104, 84, 124, (180, 176, 166, 255)); c.l([(54, 104), (50, 84)], (170, 166, 156, 255), 10); c.l([(74, 104), (78, 84)], (170, 166, 156, 255), 10)
c.p([(22, 50), (106, 50), (92, 88), (36, 88)], (196, 192, 182, 255)); c.r(18, 44, 110, 54, (206, 202, 192, 255))
rng = random.Random(7)
for k in range(14):
    x = rng.uniform(26, 102); y = rng.uniform(8, 44)
    c.l([(x, 48), (x + rng.uniform(-10, 10), y)], (60, 110, 60, 255), 3)
    c.e(x - 5, y - 5, x + 5, y + 5, rng.choice([(200, 80, 120, 255), (230, 200, 80, 255), (110, 140, 90, 255), (170, 120, 170, 255)]), w=1)
c.save('FlowerUrn')
c = C()   # cast-iron lamp post, lit
c.l([(64, 30), (64, 122)], IRON, 8); c.r(52, 112, 76, 126, IRON); c.l([(52, 46), (76, 46)], IRON, 4)
c.p([(48, 28), (80, 28), (74, 6), (54, 6)], (255, 236, 160, 255)); c.l([(48, 28), (80, 28)], IRON, 4); c.p([(52, 6), (76, 6), (64, -2)], IRON)
c.l([(64, 8), (64, 26)], IRON, 2)
c.save('IronLamppost')

# ---------------------------------------------------------------- the waxworks
c = C()   # brass rope post with a swag of red velvet rope
c.l([(30, 34), (30, 120)], BRASS, 8); c.l([(98, 34), (98, 120)], BRASS, 8)
c.e(22, 24, 38, 40, BRASSL); c.e(90, 24, 106, 40, BRASSL); c.r(18, 114, 42, 124, BRASSD); c.r(86, 114, 110, 124, BRASSD)
c.l([(30, 44), (48, 66), (64, 72), (80, 66), (98, 44)], VELVET, 7)
c.save('RopePost')
c = C()   # the curtain over the chamber of horrors
c.r(4, 6, 124, 16, BRASS)
for i in range(8):
    x = 6 + i * 15
    c.p([(x, 14), (x + 15, 14), (x + 17 + (i % 2) * 3, 122), (x - 2, 122)], VELVET if i % 2 else DRED, w=1.5)
c.r(40, 56, 88, 74, (30, 20, 20, 255), w=1.5)
c.l([(46, 65), (82, 65)], (200, 180, 120, 255), 2)
c.save('HorrorsCurtain')
c = C()   # shelf of wax heads waiting for their bodies
c.r(8, 6, 120, 124, WOODD, rad=2)
for row, y in enumerate((10, 50, 90)):
    c.r(12, y + 30, 116, y + 36, WOOD, w=1.5)
    for k in range(4):
        x = 16 + k * 25
        c.e(x, y + 2, x + 20, y + 30, WAX if (k + row) % 3 else WAXD, w=1.5)
        c.e(x + 5, y + 12, x + 8, y + 15, (60, 90, 140, 255), w=0); c.e(x + 12, y + 12, x + 15, y + 15, (60, 90, 140, 255), w=0)
        if (k + row) % 2: c.p([(x, y + 6), (x + 20, y + 6), (x + 18, y), (x + 2, y)], (90, 60, 40, 255), w=1)
c.save('HeadShelf')
c = C()   # wax melting pot on its burner, warm
c.r(30, 100, 98, 124, IRON); c.e(36, 92, 92, 110, (255, 150, 60, 255), w=1.5)
c.p([(22, 40), (106, 40), (98, 98), (30, 98)], (110, 80, 60, 255)); c.e(22, 30, 106, 50, (130, 96, 70, 255))
c.e(28, 34, 100, 48, (240, 200, 140, 255), w=1.5)
c.l([(84, 40), (110, 6)], WOODD, 4)
c.save('WaxPot')
c = C()   # a tray of glass eyes, sorted by colour
c.r(10, 30, 118, 102, (40, 30, 30, 255), rad=4); c.r(16, 36, 112, 96, (120, 30, 40, 255), w=1.5)
cols = [(60, 100, 160, 255), (90, 140, 80, 255), (110, 80, 50, 255), (130, 140, 150, 255)]
for i in range(4):
    for j in range(6):
        x, y = 22 + j * 15, 42 + i * 13
        c.e(x, y, x + 11, y + 11, WHITE, w=1); c.e(x + 3, y + 3, x + 8, y + 8, cols[i], w=0); c.e(x + 4.5, y + 4.5, x + 6.5, y + 6.5, (10, 10, 10, 255), w=0)
c.save('EyeTray')
c = C()   # the modeller's bench: a half-finished head on a turntable, tools
c.l([(18, 84), (18, 124)], WOODD, 7); c.l([(110, 84), (110, 124)], WOODD, 7); c.r(6, 70, 122, 90, WOOD, rad=2)
c.r(42, 60, 70, 72, IRONL); c.e(36, 16, 76, 62, WAX); c.e(46, 30, 52, 36, (60, 90, 140, 255), w=0)
c.p([(56, 16), (76, 30), (76, 50)], WAXD, w=1)
c.l([(84, 66), (110, 56)], (170, 170, 180, 255), 3); c.l([(88, 70), (116, 66)], WOODD, 3); c.e(96, 58, 120, 70, WAXD, w=1.5)
c.save('WaxBench')
c = C()   # a tableau in the chamber of horrors: a figure in a barred cell, a lantern
c.r(6, 8, 122, 124, (40, 34, 34, 255)); c.r(12, 14, 116, 118, (60, 50, 48, 255), w=1.5)
c.e(48, 30, 80, 60, WAX); c.p([(40, 60), (88, 60), (96, 112), (32, 112)], (50, 50, 60, 255))
c.e(56, 40, 60, 44, (20, 20, 20, 255), w=0); c.e(68, 40, 72, 44, (20, 20, 20, 255), w=0)
c.r(94, 30, 106, 46, (255, 200, 100, 255), w=1.5)
for x in range(16, 116, 14): c.l([(x, 14), (x, 118)], IRON, 4)
c.l([(12, 20), (116, 20)], IRON, 4)
c.save('CellTableau')

# ---------------------------------------------------------------- the pawnshop
c = C()   # three brass balls on their bracket, gone green
c.l([(10, 14), (118, 14)], IRON, 6); c.l([(10, 14), (10, 40)], IRON, 6)
for (x, y) in ((38, 52), (90, 52), (64, 94)):
    c.l([(x, 14), (x, y - 14)], IRON, 2)
    c.e(x - 18, y - 18, x + 18, y + 18, (120, 150, 110, 255)); c.e(x - 10, y - 12, x + 2, y - 2, (170, 190, 140, 255), w=0)
c.l([(64, 14), (64, 76)], IRON, 2)
c.save('ThreeBalls')
c = C()   # shelves to the ceiling of pledges, every one with its ticket
c.r(6, 4, 122, 126, WOODD, rad=2)
rng = random.Random(11)
for y in (8, 38, 68, 98):
    c.r(10, y + 24, 118, y + 28, WOOD, w=1)
    x = 12
    while x < 108:
        kind = rng.randrange(5); w = rng.choice((14, 18, 22))
        if kind == 0: c.e(x, y + 4, x + w, y + 24, (150, 90, 50, 255), w=1.5); c.l([(x + w / 2, y + 4), (x + w / 2, y - 2)], WOODD, 2)   # a fiddle
        elif kind == 1: c.r(x, y + 8, x + w, y + 24, rng.choice([(80, 80, 110, 255), (110, 70, 60, 255)]), w=1.5)               # a box
        elif kind == 2: c.e(x + 2, y + 2, x + 12, y + 12, (240, 220, 210, 255), w=1); c.r(x + 1, y + 12, x + 13, y + 24, (170, 90, 120, 255), w=1); w = 14   # the doll
        elif kind == 3: c.e(x, y + 10, x + w, y + 24, BRASS, w=1.5)                                                               # a clock
        else: c.r(x, y + 14, x + w, y + 24, (200, 200, 210, 255), w=1.5)                                                         # plate
        if rng.random() < 0.6: tag(c, x + 2, y + 18)
        x += w + 3
c.save('PledgeShelf')
c = C()   # a rail of Sunday coats, pledged, each with its ticket
c.l([(10, 10), (118, 10)], IRON, 5); c.l([(12, 10), (12, 124)], IRON, 5); c.l([(116, 10), (116, 124)], IRON, 5)
for i, col in enumerate([(50, 50, 60, 255), (90, 60, 40, 255), (40, 60, 50, 255), (70, 70, 80, 255), (30, 30, 40, 255)]):
    x = 20 + i * 19
    c.l([(x + 9, 10), (x + 9, 18)], IRON, 2)
    c.p([(x, 18), (x + 18, 18), (x + 20, 108), (x - 2, 108)], col, w=1.5); c.l([(x + 9, 22), (x + 9, 100)], (0, 0, 0, 120), 1)
    tag(c, x + 4, 60 + (i % 2) * 10)
c.save('PledgedCoats')
c = C()   # pledged fiddles and a banjo hung on the wall, ticketed
c.r(4, 4, 124, 124, (120, 90, 64, 255), rad=2)
for i, x in enumerate((24, 56, 88)):
    c.l([(x + 8, 8), (x + 8, 46)], (60, 40, 30, 255), 5)
    if i == 1: c.e(x - 8, 46, x + 24, 78, (230, 220, 190, 255)); c.e(x - 4, 50, x + 20, 74, (200, 190, 160, 255), w=1)
    else: c.e(x - 4, 46, x + 20, 72, (160, 90, 40, 255)); c.e(x - 6, 68, x + 22, 104, (160, 90, 40, 255)); c.e(x + 5, 70, x + 11, 76, (30, 20, 10, 255), w=0)
    c.e(x + 4, 4, x + 12, 12, (60, 40, 30, 255)); tag(c, x + 10, 98)
c.save('FiddleRack')
c = C()   # the window display: rings and watches on velvet, every one unredeemed
c.r(4, 40, 124, 124, (80, 60, 40, 255), rad=2); c.p([(10, 46), (118, 46), (110, 118), (18, 118)], (40, 30, 70, 255))
rng = random.Random(5)
for k in range(9):
    x, y = 24 + (k % 3) * 32, 56 + (k // 3) * 20
    if k % 2: c.e(x, y, x + 14, y + 14, (220, 200, 120, 255), w=2); c.e(x + 4, y + 4, x + 10, y + 10, (40, 30, 70, 255), w=0)
    else: c.e(x, y, x + 16, y + 16, (230, 230, 220, 255), w=2); c.l([(x + 8, y + 8), (x + 8, y + 3)], IRON, 1.5); c.l([(x + 8, y + 8), (x + 12, y + 8)], IRON, 1.5)
c.r(8, 6, 120, 40, (180, 210, 220, 120), w=2); c.l([(20, 12), (40, 34)], (255, 255, 255, 160), 2)
c.save('WindowDisplay')
c = C()   # the broker's safe
c.r(18, 10, 110, 120, (50, 64, 60, 255), rad=4); c.r(26, 18, 102, 104, (64, 80, 74, 255), w=2)
c.e(52, 44, 76, 68, BRASS); c.l([(64, 48), (64, 56)], IRON, 2); c.l([(84, 50), (94, 50)], BRASS, 5); c.l([(84, 64), (94, 64)], BRASS, 5)
c.r(40, 84, 88, 94, BRASSD, w=1.5); c.r(22, 112, 34, 124, IRON); c.r(94, 112, 106, 124, IRON)
c.save('PawnSafe')
c = C()   # the broker's own shelf: parcels in brown paper, each with a name
c.r(8, 20, 120, 124, WOODD, rad=2)
for y in (24, 64):
    c.r(12, y + 34, 116, y + 38, WOOD, w=1)
    for k in range(4):
        x = 14 + k * 25
        c.r(x, y + 8, x + 22, y + 34, (190, 150, 100, 255), w=1.5); c.l([(x + 11, y + 8), (x + 11, y + 34)], (150, 120, 80, 255), 1.5)
        c.l([(x, y + 21), (x + 22, y + 21)], (150, 120, 80, 255), 1.5); c.l([(x + 4, y + 14), (x + 9, y + 14)], (60, 50, 40, 255), 1)
c.save('BrokersShelf')

# ---------------------------------------------------------------- the weather station
c = C()   # rain gauge: a copper funnel on a can, sunk in the turf
c.e(30, 98, 98, 124, (90, 120, 80, 255), w=1.5)
c.r(44, 40, 84, 110, (190, 120, 70, 255)); c.r(48, 44, 80, 106, (210, 140, 90, 255), w=1)
c.e(36, 26, 92, 48, (200, 130, 80, 255)); c.e(44, 30, 84, 44, (90, 60, 40, 255), w=1)
c.r(86, 60, 96, 110, (230, 230, 240, 160), w=1.5); c.l([(88, 90), (94, 90)], (60, 90, 160, 255), 2)
c.save('RainGauge')
c = C()   # anemometer: three cups on a mast, turning
c.l([(64, 40), (64, 124)], (220, 220, 220, 255), 6); c.l([(48, 124), (80, 124)], IRON, 4)
for k in range(3):
    a = k * 2 * math.pi / 3 + 0.4
    x, y = 64 + math.cos(a) * 40, 34 + math.sin(a) * 18
    c.l([(64, 34), (x, y)], IRON, 3); c.e(x - 10, y - 8, x + 10, y + 8, (220, 220, 220, 255)); c.e(x - 6, y - 4, x + 4, y + 6, (150, 150, 150, 255), w=0)
c.e(58, 28, 70, 40, IRON)
c.l([(64, 70), (96, 66)], IRON, 2); c.p([(96, 58), (118, 66), (96, 74)], RED, w=1.5)
c.save('Anemometer')
c = C()   # banjo barometer on the wall
c.l([(64, 6), (64, 18)], BRASS, 2)
c.e(40, 14, 88, 40, (120, 70, 40, 255)); c.r(54, 36, 74, 70, (120, 70, 40, 255)); c.e(22, 62, 106, 124, (120, 70, 40, 255))
c.e(32, 72, 96, 120, (236, 232, 214, 255), w=2)
for k, w in enumerate(('RAIN', 'CHANGE', 'FAIR')):
    a = math.pi * (0.85 + k * 0.33); c.l([(64 + math.cos(a) * 22, 96 + math.sin(a) * 22), (64 + math.cos(a) * 28, 96 + math.sin(a) * 28)], IRON, 2)
c.l([(64, 96), (48, 82)], IRON, 3); c.l([(64, 96), (78, 80)], BRASS, 2); c.e(60, 92, 68, 100, BRASS, w=1)
c.e(54, 20, 74, 34, (236, 232, 214, 255), w=1.5); c.l([(64, 22), (64, 32)], RED, 2)
c.save('Barometer')
c = C()   # plan chest of chart drawers, a chart pulled half out
c.r(6, 20, 122, 120, WOOD, rad=2)
for k in range(6):
    y = 26 + k * 15.5
    c.r(12, y, 116, y + 13, (156, 112, 70, 255), w=1.5); c.r(56, y + 5, 72, y + 8, BRASS, w=0.5)
c.p([(20, 58), (100, 54), (110, 74), (28, 80)], (230, 236, 240, 255), w=1.5)
for k in range(4): c.l([(30 + k * 4, 76 - k * 4), (60 + k * 10, 60 + k * 2), (100 - k * 2, 66 + k)], (120, 140, 200, 255), 1)
c.save('ChartChest')
c = C()   # the forecaster's desk with the forecast book open, a pen, a lamp
c.l([(18, 84), (18, 124)], WOODD, 7); c.l([(110, 84), (110, 124)], WOODD, 7); c.r(6, 62, 122, 88, WOOD, rad=2)
c.p([(30, 70), (62, 64), (64, 84), (30, 84)], PAPER, w=1.5); c.p([(64, 64), (96, 70), (96, 84), (64, 84)], PAPER, w=1.5)
for k in range(4): c.l([(34, 72 + k * 3), (58, 68 + k * 3.5)], (60, 60, 90, 255), 1); c.l([(68, 68 + k * 3.5), (92, 73 + k * 3)], (60, 60, 90, 255), 1)
c.l([(98, 78), (116, 66)], IRON, 2); c.l([(14, 60), (14, 30)], BRASS, 3); c.p([(4, 32), (28, 32), (22, 18), (10, 18)], (60, 120, 80, 255))
c.save('ForecastDesk')
c = C()   # sunshine recorder: a glass ball on a stone pedestal, its card scorched in a line
c.r(40, 84, 88, 124, (190, 186, 176, 255)); c.r(32, 74, 96, 86, (206, 202, 192, 255))
c.p([(26, 50), (102, 50), (96, 74), (32, 74)], BRASS); c.l([(34, 64), (94, 64)], (40, 30, 20, 255), 2)
c.e(36, 10, 92, 66, (200, 230, 240, 200), w=2); c.e(48, 18, 62, 32, (255, 255, 255, 220), w=0)
c.save('SunshineRecorder')
c = C()   # the signal mast with a storm cone hoisted, point down: gale expected from the south
c.l([(64, 4), (64, 124)], (230, 230, 230, 255), 6); c.l([(30, 20), (98, 20)], (230, 230, 230, 255), 4)
c.l([(30, 20), (64, 124)], IRON, 1); c.l([(98, 20), (64, 124)], IRON, 1)
c.p([(44, 34), (84, 34), (64, 74)], (30, 30, 34, 255)); c.r(54, 112, 74, 126, (150, 150, 150, 255))
c.save('StormCone')
c = C()   # the wireless set: a cabinet with a fretwork speaker, its dial lit
c.r(16, 20, 112, 120, (120, 76, 44, 255), rad=8); c.r(24, 28, 104, 80, (90, 56, 30, 255), w=2)
for k in range(5): c.e(32 + k * 14, 32, 48 + k * 14, 76, None, ol=(200, 170, 110, 255), w=2)
c.r(30, 88, 98, 104, (255, 220, 140, 255), w=1.5); c.l([(60, 88), (62, 104)], RED, 1.5)
c.e(30, 106, 40, 116, BRASS); c.e(88, 106, 98, 116, BRASS)
c.save('WirelessSet')

# ---------------------------------------------------------------- the motor garage
def car(c, x0, y0, x1, y1, body, glass=(160, 190, 200, 255)):
    w = x1 - x0; h = y1 - y0
    for (ax, ay) in ((x0 - 2, y0 + h * 0.18), (x1 - 8, y0 + h * 0.18), (x0 - 2, y0 + h * 0.7), (x1 - 8, y0 + h * 0.7)): c.r(ax, ay, ax + 10, ay + h * 0.16, RUBBER, rad=2)
    c.r(x0 + 4, y0, x1 - 4, y1, body, rad=10)
    c.r(x0 + 10, y0 + h * 0.06, x1 - 10, y0 + h * 0.28, tuple(max(0, v - 30) for v in body[:3]) + (255,), rad=4, w=1.5)
    c.r(x0 + 10, y0 + h * 0.3, x1 - 10, y0 + h * 0.42, glass, rad=3, w=1.5)
    c.r(x0 + 10, y0 + h * 0.44, x1 - 10, y0 + h * 0.8, tuple(max(0, v - 15) for v in body[:3]) + (255,), rad=4, w=1.5)
    c.e(x0 + 8, y0 + 2, x0 + 16, y0 + 8, (255, 240, 180, 255), w=1); c.e(x1 - 16, y0 + 2, x1 - 8, y0 + 8, (255, 240, 180, 255), w=1)
c = C()   # a motor car booked in and never collected (top view, bonnet north)
car(c, 26, 4, 102, 124, (60, 80, 110, 255)); tag(c, 70, 100)
c.save('MotorCar')
c = C()   # a car up on the ramp, its wheels hanging, the ramp's rails under it
c.r(18, 2, 30, 126, (170, 150, 60, 255)); c.r(98, 2, 110, 126, (170, 150, 60, 255))
for y in range(8, 124, 12): c.l([(18, y), (30, y + 6)], (40, 40, 40, 255), 2); c.l([(98, y), (110, y + 6)], (40, 40, 40, 255), 2)
car(c, 30, 10, 98, 118, (120, 40, 40, 255))
c.r(52, 120, 76, 126, IRONL)
c.save('CarOnRamp')
c = C()   # a stack of tyres
for k in range(5):
    y = 102 - k * 20
    c.e(18 + (k % 2) * 4, y - 8, 110 + (k % 2) * 4 - 4, y + 20, RUBBER, w=2); c.e(40 + (k % 2) * 4, y - 2, 88 + (k % 2) * 4, y + 12, (70, 70, 74, 255), w=1.5)
c.e(44, 6, 84, 20, (20, 20, 22, 255), w=1)
c.save('TyreStack')
c = C()   # an oil drum, its paint gone, a funnel in the top
c.r(30, 14, 98, 124, (140, 50, 40, 255), rad=6); c.e(30, 6, 98, 26, (110, 40, 30, 255))
for y in (48, 88): c.l([(30, y), (98, y)], (90, 30, 24, 255), 4)
c.e(56, 10, 72, 20, OIL, w=1.5); c.p([(50, 4), (78, 4), (68, 14), (60, 14)], (170, 170, 170, 255), w=1.5)
c.r(44, 60, 84, 78, (220, 200, 120, 255), w=1.5)
c.save('OilDrum')
c = C()   # the mechanic's bench, tools laid out in order, a vice at the end
c.l([(18, 84), (18, 124)], IRON, 7); c.l([(110, 84), (110, 124)], IRON, 7); c.r(6, 64, 122, 86, (110, 90, 70, 255), rad=2)
for k, x in enumerate(range(16, 92, 12)):
    c.l([(x, 70), (x + 4, 82)], (170, 175, 185, 255), 3); c.e(x - 2, 66, x + 4, 72, (170, 175, 185, 255), w=1)
c.r(96, 50, 118, 66, IRON); c.r(92, 46, 122, 52, IRONL); c.l([(98, 44), (118, 40)], IRONL, 3)
c.r(10, 4, 118, 50, (160, 140, 110, 255), w=1.5)
for x, y in ((20, 14), (40, 18), (58, 12), (76, 20)): c.l([(x, y), (x + 10, y + 22)], (150, 155, 165, 255), 3); c.e(x - 3, y - 3, x + 3, y + 3, IRON, w=0)
c.save('MechanicsBench')
# ---------------------------------------------------------------- second round: pieces of our own where a borrowed one's words were wrong
c = C()   # the band's instruments left on their chairs: a euphonium, a side drum, a cornet
c.l([(20, 122), (24, 86)], IRON, 3); c.l([(46, 122), (42, 86)], IRON, 3); c.r(14, 76, 52, 90, (150, 40, 40, 255), rad=3)
c.e(22, 40, 70, 84, BRASS); c.e(32, 50, 60, 74, BRASSL, w=1.5); c.l([(60, 44), (84, 14)], BRASS, 8); c.e(78, 4, 100, 22, BRASSD)
c.e(72, 84, 118, 106, (230, 225, 210, 255)); c.r(72, 95, 118, 120, (40, 80, 150, 255)); c.e(72, 108, 118, 128, (230, 225, 210, 255), w=1.5)
for x in range(76, 116, 8): c.l([(x, 98), (x + 4, 118)], (230, 200, 120, 255), 1.5)
c.l([(84, 80), (100, 70)], WOOD, 2); c.l([(104, 80), (96, 68)], WOOD, 2)
c.save('BandInstruments')
c = C()   # the park keeper's rack: a rake, a broom, a hoe, a spade, a ball of twine
c.r(6, 10, 122, 22, WOODD, rad=2)
for i, x in enumerate((20, 42, 64, 86, 108)):
    c.l([(x, 16), (x, 120)], WOOD, 4)
    if i == 0: c.l([(x - 12, 116), (x + 12, 116)], IRON, 4); [c.l([(xx, 116), (xx, 124)], IRON, 2) for xx in range(x - 11, x + 12, 4)]
    elif i == 1: c.r(x - 12, 102, x + 12, 124, (190, 160, 90, 255), rad=2)
    elif i == 2: c.r(x - 8, 108, x + 8, 120, IRON)
    elif i == 3: c.p([(x - 9, 96), (x + 9, 96), (x + 7, 124), (x - 7, 124)], STEELD)
    else: c.e(x - 10, 40, x + 10, 60, (210, 190, 140, 255))
c.save('KeepersTools')
c = C()   # the kings' throne, gilt and red, a crown left on the seat
c.p([(30, 120), (30, 20), (44, 4), (64, 14), (84, 4), (98, 20), (98, 120)], (200, 164, 76, 255))
c.r(40, 24, 88, 84, (140, 24, 48, 255), rad=6); c.r(22, 80, 106, 104, (200, 164, 76, 255), rad=3); c.r(30, 84, 98, 100, (160, 30, 54, 255), w=1.5)
c.p([(50, 92), (54, 78), (60, 88), (64, 76), (68, 88), (74, 78), (78, 92)], BRASSL, w=1.5)
c.l([(30, 104), (30, 124)], BRASSD, 6); c.l([(98, 104), (98, 124)], BRASSD, 6)
c.save('WaxThrone')
c = C()   # the garage's job board: cards on hooks, one for every car booked in
c.r(6, 6, 122, 122, (110, 84, 60, 255), rad=3); c.r(12, 12, 116, 116, (150, 120, 84, 255), w=1.5)
rng = random.Random(9)
for i in range(4):
    for j in range(5):
        x, y = 16 + j * 20, 18 + i * 24
        c.e(x + 7, y - 2, x + 11, y + 2, IRON, w=0)
        c.r(x + rng.uniform(-1, 1), y, x + 17, y + 20, rng.choice([PAPER, (240, 220, 170, 255), (220, 230, 240, 255)]), w=1)
        for k in range(3): c.l([(x + 3, y + 5 + k * 5), (x + 14, y + 5 + k * 5)], (90, 90, 110, 255), 1)
c.save('JobBoard')
c = C()   # the coastguard's glass on its tripod, pointed out to sea through the window
c.l([(64, 70), (30, 124)], WOODD, 4); c.l([(64, 70), (98, 124)], WOODD, 4); c.l([(64, 70), (64, 124)], WOODD, 4)
c.l([(22, 82), (110, 34)], BRASS, 14); c.l([(22, 82), (110, 34)], BRASSL, 4); c.e(100, 24, 120, 44, BRASSD); c.e(14, 76, 28, 90, IRON)
c.r(56, 60, 72, 72, IRON)
c.save('LookoutGlass')
c = C()   # a pledged gramophone, its horn green, a ticket on the crank
c.r(26, 82, 98, 122, (110, 70, 40, 255), rad=3); c.e(34, 74, 90, 92, (30, 30, 30, 255)); c.e(56, 80, 68, 86, RED, w=0)
c.l([(84, 82), (84, 60)], BRASSD, 4); c.p([(84, 60), (60, 8), (124, 4), (118, 30)], (110, 150, 110, 255)); c.e(58, 2, 126, 36, None, ol=(80, 110, 80, 255), w=3)
c.l([(98, 100), (116, 106)], IRON, 3); tag(c, 108, 110)
c.save('Gramophone')
c = C()   # a shelf of pledged mantel clocks, every one telling a different time
c.r(4, 40, 124, 124, WOODD, rad=2); c.r(8, 82, 120, 86, WOOD, w=1)
rng = random.Random(3)
for row, y in enumerate((44, 88)):
    for k in range(3):
        x = 10 + k * 38
        c.p([(x, y + 34), (x, y + 10), (x + 16, y), (x + 32, y + 10), (x + 32, y + 34)], rng.choice([(120, 70, 40, 255), (60, 40, 30, 255), (150, 110, 60, 255)]))
        c.e(x + 6, y + 9, x + 26, y + 29, WHITE, w=1.5); a = rng.uniform(0, 6.28)
        c.l([(x + 16, y + 19), (x + 16 + math.cos(a) * 7, y + 19 + math.sin(a) * 7)], IRON, 1.5); c.l([(x + 16, y + 19), (x + 16, y + 13)], IRON, 1.5)
        tag(c, x + 20, y + 30)
c.save('MantelClocks')
c = C()   # the square's clock on its cast-iron pillar, two faces, stopped
c.l([(64, 60), (64, 122)], IRON, 10); c.r(46, 112, 82, 126, IRON); c.r(54, 54, 74, 62, IRONL)
c.e(28, 6, 100, 58, IRON); c.e(32, 10, 96, 54, (240, 236, 220, 255), w=1.5)
for k in range(12):
    a = k * math.pi / 6; c.l([(64 + math.cos(a) * 26, 32 + math.sin(a) * 18), (64 + math.cos(a) * 30, 32 + math.sin(a) * 20)], IRON, 2)
c.l([(64, 32), (64, 18)], IRON, 3); c.l([(64, 32), (80, 38)], IRON, 2.5)
c.save('SquareClock')
print('drawn')
