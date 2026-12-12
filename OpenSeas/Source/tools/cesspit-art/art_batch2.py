# Batch 2 furniture: library, lost property office, clockworks, nursery, fairground, menagerie.
#   python art_batch2.py "<...>/Source/staged/files/Textures/OpenSeas/Cesspit/Features"
import math, random
from furniture_base import *
BRASS = (200, 164, 76, 255); BRASSD = (150, 118, 50, 255); BRASSL = (232, 204, 120, 255); IRON = (60, 62, 68, 255)
GREEN = (60, 110, 80, 255); LEATHER = (120, 60, 40, 255); OAK = (168, 120, 74, 255); RED = (180, 50, 50, 255)
BOOKS = [(140, 40, 40, 255), (40, 70, 120, 255), (60, 100, 60, 255), (150, 110, 50, 255), (90, 60, 100, 255), (120, 90, 70, 255)]
PAPER = (226, 220, 200, 255); TAG = (190, 150, 100, 255); STRAW = (226, 196, 110, 255); STRAWD = (190, 156, 80, 255)
PASTEL = [(240, 200, 210, 255), (200, 220, 240, 255), (240, 230, 190, 255), (210, 236, 210, 255)]

def gear(c, cx, cy, r, teeth, col, dcol, hole=True):
    pts = []
    for i in range(teeth * 2):
        a = i * math.pi / teeth
        rr = r if i % 2 == 0 else r * 0.86
        a0, a1 = a - math.pi / teeth * 0.45, a + math.pi / teeth * 0.45
        pts += [(cx + math.cos(a0) * rr, cy + math.sin(a0) * rr), (cx + math.cos(a1) * rr, cy + math.sin(a1) * rr)]
    c.p(pts, col)
    c.e(cx - r * 0.7, cy - r * 0.7, cx + r * 0.7, cy + r * 0.7, dcol, w=2)
    for k in range(5):
        a = k * 2 * math.pi / 5 + 0.3
        c.l([(cx + math.cos(a) * r * 0.2, cy + math.sin(a) * r * 0.2), (cx + math.cos(a) * r * 0.66, cy + math.sin(a) * r * 0.66)], col, max(3, r * 0.14))
    c.e(cx - r * 0.2, cy - r * 0.2, cx + r * 0.2, cy + r * 0.2, col)
    if hole: c.e(cx - r * 0.08, cy - r * 0.08, cx + r * 0.08, cy + r * 0.08, IRON, w=1)

# ---- the library
c = C()   # reading desk: a leather-topped desk, a green-shaded lamp, an open book
c.l([(20, 84), (20, 122)], WOODD, 7); c.l([(108, 84), (108, 122)], WOODD, 7)
c.r(6, 60, 122, 88, WOOD, rad=2); c.r(14, 64, 114, 84, GREEN, w=1.5)
c.p([(40, 74), (62, 68), (64, 84), (40, 84)], PAPER, w=1.5); c.p([(64, 68), (88, 74), (88, 84), (64, 84)], PAPER, w=1.5)
c.l([(100, 66), (100, 36)], BRASS, 4); c.p([(84, 38), (116, 38), (108, 22), (92, 22)], (50, 140, 80, 255)); c.e(94, 60, 106, 68, BRASS)
c.save('ReadingDesk')
c = C()   # card catalogue: a cabinet of many small drawers with brass pulls and card labels
c.r(10, 12, 118, 122, OAK, rad=2)
for i in range(6):
    for j in range(5):
        x, y = 16 + j * 20.4, 18 + i * 17
        c.r(x, y, x + 18, y + 15, (186, 138, 88, 255), w=1.5); c.r(x + 5, y + 3, x + 13, y + 7, PAPER, w=0.8); c.e(x + 7, y + 9, x + 11, y + 13, BRASS, w=0.8)
c.r(52, 52, 72, 64, (186, 138, 88, 255), w=1.5)
c.save('CardCatalogue')
c = C()   # a bookcase toppled on its face, books spilled out in a fan
c.p([(10, 30), (100, 12), (118, 56), (28, 76)], WOODD); c.p([(18, 34), (98, 18), (110, 52), (30, 68)], (80, 56, 36, 255), w=1.5)
rng = random.Random(4)
for k in range(16):
    x, y = rng.uniform(14, 110), rng.uniform(70, 118); w, h = rng.uniform(10, 18), rng.uniform(6, 10)
    a = rng.uniform(-0.6, 0.6); cx, cy = x, y
    pts = [(cx + math.cos(a) * dx - math.sin(a) * dy, cy + math.sin(a) * dx + math.cos(a) * dy) for dx, dy in ((-w / 2, -h / 2), (w / 2, -h / 2), (w / 2, h / 2), (-w / 2, h / 2))]
    c.p(pts, rng.choice(BOOKS), w=1.5)
c.save('FallenBooks')
c = C()   # a library ladder leaning, on its brass rail
c.l([(30, 122), (54, 6)], OAK, 7); c.l([(78, 122), (102, 6)], OAK, 7)
for k in range(8):
    t = (k + 0.5) / 8; y = 122 - t * 116
    c.l([(30 + t * 24, y), (78 + t * 24, y)], WOODD, 4)
c.l([(10, 10), (122, 10)], BRASS, 5); c.e(48, 2, 60, 14, BRASSD); c.e(96, 2, 108, 14, BRASSD)
c.save('LibraryLadder')

# ---- the lost property office
c = C()   # the counter with its brass bell
c.r(4, 56, 124, 122, OAK, rad=2); c.r(10, 64, 118, 116, (150, 104, 62, 255), w=1.5); c.r(2, 48, 126, 60, (120, 84, 54, 255), rad=2)
c.e(48, 24, 80, 52, BRASS); c.e(52, 26, 76, 40, BRASSL, w=0); c.e(60, 16, 68, 26, BRASSD); c.r(40, 48, 88, 54, BRASSD, rad=2, w=1.5)
c.r(90, 34, 116, 48, PAPER, w=1.5); c.l([(94, 40), (112, 40)], (120, 110, 90, 255), 1.5)
c.save('CounterBell')
c = C()   # a plain wooden bench with a slatted back
for x in (16, 112): c.l([(x, 74), (x, 122)], WOODD, 6)
c.r(6, 70, 122, 84, WOOD, rad=2)
for y in (24, 40, 56): c.r(8, y, 120, y + 10, WOOD, rad=2)
for x in (16, 112): c.l([(x, 24), (x, 72)], WOODD, 6)
c.save('Bench')
c = C()   # a heap of lost things, each tagged: a suitcase, an umbrella, a boot, a hat, a teddy
c.r(10, 70, 76, 116, (120, 80, 50, 255), rad=4); c.l([(10, 92), (76, 92)], (90, 60, 40, 255), 2); c.r(34, 62, 52, 70, (90, 60, 40, 255), w=2)
c.p([(60, 96), (118, 40), (122, 46), (66, 102)], (40, 40, 60, 255)); c.l([(118, 40), (124, 30)], IRON, 3)
c.p([(80, 104), (104, 104), (118, 116), (118, 124), (80, 124)], (70, 50, 36, 255))
c.e(14, 40, 58, 64, (60, 60, 70, 255)); c.e(24, 26, 48, 50, (70, 70, 80, 255))
c.e(84, 60, 110, 88, (170, 130, 80, 255)); c.e(86, 52, 96, 62, (170, 130, 80, 255)); c.e(98, 52, 108, 62, (170, 130, 80, 255))
for x, y in ((40, 100), (70, 60), (100, 92), (30, 48)): c.r(x, y, x + 10, y + 6, TAG, w=1); c.l([(x, y + 3), (x - 6, y - 2)], (120, 100, 80, 255), 1)
c.save('LostHeap')
c = C()   # an umbrella stand crammed with umbrellas and walking sticks, tags on all of them
c.r(34, 60, 94, 122, (140, 140, 150, 255), rad=4); c.r(40, 66, 88, 116, (110, 110, 120, 255), w=1.5)
for i, (x, col) in enumerate(((40, (40, 40, 60, 255)), (52, RED), (64, (40, 80, 60, 255)), (76, (60, 40, 80, 255)), (88, (40, 40, 40, 255)))):
    c.p([(x - 8, 64), (x + 8, 64), (x + 2, 14), (x - 2, 14)], col); c.l([(x, 14), (x + 4 - i * 2, 4)], IRON, 3)
c.r(70, 40, 80, 46, TAG, w=1)
c.save('UmbrellaStand')
c = C()   # a clerk's high desk: a sloped top, a fat ledger open on it, an inkwell and pen
c.l([(22, 80), (18, 122)], WOODD, 7); c.l([(106, 80), (110, 122)], WOODD, 7); c.l([(20, 108), (108, 108)], WOODD, 4)
c.p([(8, 40), (120, 40), (124, 84), (4, 84)], OAK); c.r(4, 32, 124, 42, (130, 90, 56, 255), rad=2)
c.p([(26, 48), (62, 44), (64, 78), (24, 80)], PAPER, w=1.5); c.p([(64, 44), (100, 48), (102, 80), (64, 78)], PAPER, w=1.5)
for y in (54, 60, 66, 72): c.l([(30, y), (58, y - 1)], (150, 140, 120, 255), 1); c.l([(70, y - 1), (96, y)], (150, 140, 120, 255), 1)
c.e(104, 18, 118, 32, IRON); c.l([(112, 22), (100, 4)], (220, 220, 220, 255), 2)
c.save('LedgerDesk')

# ---- the clockworks
c = C(); gear(c, 64, 64, 60, 24, BRASS, BRASSD); c.save('GearWheel')          # 5x5
c = C()   # the escapement: the escape wheel and the anchor rocking over it (3x3)
gear(c, 64, 80, 40, 15, BRASSL, BRASSD)
c.p([(20, 30), (64, 52), (108, 30), (112, 40), (70, 62), (70, 70), (58, 70), (58, 62), (16, 40)], (110, 120, 130, 255))
c.p([(16, 40), (26, 36), (34, 62), (26, 64)], (90, 100, 110, 255)); c.p([(112, 40), (102, 36), (94, 62), (102, 64)], (90, 100, 110, 255))
c.e(56, 4, 72, 20, IRON); c.l([(64, 20), (64, 52)], IRON, 5)
c.save('Escapement')
c = C()   # the pendulum's bob: a great brass disc on the end of its rod (3x3)
c.l([(64, 0), (64, 30)], (90, 92, 100, 255), 10)
c.e(10, 22, 118, 126, BRASS, w=4); c.e(22, 34, 106, 114, BRASSL, w=1.5); c.e(36, 46, 74, 80, (246, 230, 170, 255), w=0)
c.save('PendulumBob')
c = C(); gear(c, 64, 70, 40, 12, (180, 150, 80, 255), BRASSD); c.save('Cog')

# ---- the nursery
c = C()   # a nursing chair that rocks: a high back, curved rockers, a shawl over one arm
c.l([(14, 112), (40, 124), (88, 124), (116, 112)], WOODD, 6)
c.l([(30, 120), (30, 70)], WOOD, 5); c.l([(98, 120), (98, 70)], WOOD, 5)
c.r(26, 66, 102, 80, WOOD, rad=3)
c.r(30, 10, 98, 66, WOOD, rad=8); c.r(38, 16, 90, 62, (150, 108, 70, 255), w=1.5)
for x in (48, 64, 80): c.l([(x, 18), (x, 60)], WOODD, 3)
c.p([(84, 30), (106, 34), (104, 84), (90, 80)], PASTEL[0], w=2)
c.save('RockingChair')
c = C()   # a toy chest, its lid up, a teddy and a drum and blocks inside
c.p([(10, 16), (118, 16), (110, 50), (18, 50)], (90, 130, 160, 255))
c.r(10, 50, 118, 120, (110, 150, 180, 255), rad=3); c.l([(10, 76), (118, 76)], (80, 110, 140, 255), 3)
for k, x in enumerate((20, 42, 64, 86)): c.r(x, 86, x + 18, 108, PASTEL[k], rad=2, w=1.5)
c.e(20, 36, 52, 62, (170, 130, 80, 255)); c.e(22, 28, 32, 38, (170, 130, 80, 255)); c.e(40, 28, 50, 38, (170, 130, 80, 255))
c.e(66, 34, 100, 56, RED); c.l([(70, 40), (96, 52)], BRASSL, 2)
c.save('ToyChest')
c = C()   # the nursery fire: a small grate, coals still red, a brass fireguard round it
c.r(16, 10, 112, 92, (170, 90, 70, 255)); c.r(24, 2, 104, 14, (120, 90, 70, 255))
c.r(36, 40, 92, 90, (40, 34, 30, 255)); c.e(42, 62, 86, 88, (240, 120, 50, 255), w=0); c.e(50, 70, 78, 86, (255, 200, 90, 255), w=0)
c.r(10, 70, 118, 122, None, BRASS, 4, rad=6)
for x in range(18, 112, 8): c.l([(x, 72), (x, 120)], BRASSD, 1.5)
c.save('NurseryFire')
c = C()   # a clothes horse hung with little vests and nappies
c.l([(14, 122), (24, 10)], OAK, 6); c.l([(114, 122), (104, 10)], OAK, 6)
for y in (24, 60, 96): c.l([(20, y), (108, y)], OAK, 4)
for k, (x, y) in enumerate(((28, 24), (60, 24), (88, 24), (36, 60), (72, 60), (44, 96), (80, 96))):
    c.r(x, y, x + 20, y + 26, MILK if k % 2 else PASTEL[k % 4], rad=2, w=1.5)
c.save('ClothesHorse')
c = C()   # a tin bath on the floor, a jug and a towel
c.e(8, 30, 120, 112, (170, 176, 182, 255)); c.e(18, 40, 110, 102, (130, 138, 146, 255), w=2); c.e(26, 48, 102, 94, (110, 140, 150, 255), w=0)
c.r(0, 62, 12, 78, (150, 156, 162, 255), rad=3); c.r(116, 62, 128, 78, (150, 156, 162, 255), rad=3)
c.r(84, 4, 124, 30, PASTEL[1], rad=3, w=1.5)
c.save('TinBath')

# ---- the fairground
c = C()   # the big wheel, seen from the front: a spoked wheel on an A-frame, little gondolas round it (big)
c.l([(30, 124), (64, 64)], (200, 60, 60, 255), 6); c.l([(98, 124), (64, 64)], (200, 60, 60, 255), 6)
c.e(10, 10, 118, 118, None, (230, 220, 200, 255), 4); c.e(24, 24, 104, 104, None, (200, 190, 170, 255), 2)
for k in range(12):
    a = k * math.pi / 6; c.l([(64, 64), (64 + math.cos(a) * 54, 64 + math.sin(a) * 54)], (220, 210, 190, 255), 2)
for k in range(12):
    a = k * math.pi / 6 + 0.26; x, y = 64 + math.cos(a) * 54, 64 + math.sin(a) * 54
    c.r(x - 6, y - 2, x + 6, y + 9, PASTEL[k % 4] if k % 3 else RED, rad=3, w=1.5)
c.e(56, 56, 72, 72, BRASS)
for k in range(10):
    a = k * math.pi / 5; c.e(64 + math.cos(a) * 54 - 2, 64 + math.sin(a) * 54 - 2, 64 + math.cos(a) * 54 + 2, 64 + math.sin(a) * 54 + 2, (255, 240, 150, 255), w=0)
c.save('BigWheel')
c = C()   # a prize stall: a striped canopy, shelves of prizes (dolls, goldfish bowls, teddies), a counter
c.r(10, 44, 118, 122, WOOD, rad=2); c.r(16, 50, 112, 98, (60, 40, 30, 255), w=1.5)
for y in (66, 84): c.l([(16, y), (112, y)], OAK, 3)
rng = random.Random(7)
for y in (52, 70, 86):
    for x in range(20, 108, 12):
        k = rng.randrange(3)
        if k == 0: c.e(x, y, x + 10, y + 10, (180, 220, 240, 255), w=1); c.e(x + 3, y + 5, x + 7, y + 8, (240, 140, 40, 255), w=0)
        elif k == 1: c.e(x + 1, y + 2, x + 9, y + 12, (170, 130, 80, 255), w=1)
        else: c.r(x + 2, y, x + 8, y + 12, PASTEL[rng.randrange(4)], w=1)
c.r(6, 98, 122, 108, OAK, rad=2)
for i in range(8): c.p([(4 + i * 15, 12), (19 + i * 15, 12), (19 + i * 15, 44), (4 + i * 15, 44)], RED if i % 2 == 0 else MILK, w=1.5)
for i in range(8): c.p([(4 + i * 15, 44), (19 + i * 15, 44), (11.5 + i * 15, 54)], RED if i % 2 == 0 else MILK, w=1.5)
c.save('PrizeStall')
c = C()   # the fairground organ: a gilded front of pipes, drums and little figures
c.r(6, 30, 122, 122, (140, 40, 60, 255), rad=4); c.r(14, 38, 114, 114, (110, 30, 50, 255), w=1.5)
for i, x in enumerate(range(20, 110, 8)): c.r(x, 40 + abs(i - 5) * 4, x + 6, 96, BRASSL, rad=3, w=1.5)
c.e(18, 92, 40, 114, (230, 220, 200, 255)); c.e(88, 92, 110, 114, (230, 220, 200, 255))
c.p([(6, 30), (64, 4), (122, 30)], BRASS); c.e(56, 10, 72, 26, (240, 230, 200, 255))
c.r(52, 98, 76, 120, (30, 60, 110, 255), rad=3)
c.save('FairOrgan')
c = C()   # a dodgem car, its pole up to the ceiling grid, a rubber bumper round it
c.r(14, 40, 114, 118, (30, 30, 30, 255), rad=20); c.r(22, 44, 106, 112, (60, 150, 200, 255), rad=16)
c.r(36, 72, 92, 104, (40, 40, 50, 255), rad=8); c.e(42, 54, 64, 70, (40, 40, 40, 255))
c.l([(84, 58), (90, 2)], (180, 180, 190, 255), 4); c.e(84, 0, 96, 8, (240, 230, 150, 255))
c.save('Dodgem')
c = C()   # a ticket booth: a little striped kiosk with a window and a roll of tickets
c.r(22, 40, 106, 124, (230, 220, 200, 255), rad=2)
for x in range(22, 106, 14): c.r(x, 40, x + 7, 124, RED, w=0)
c.r(22, 40, 106, 124, None, rad=2)
c.r(36, 56, 92, 88, (40, 40, 50, 255), w=2); c.r(40, 60, 88, 84, (90, 120, 140, 255), w=0)
c.p([(12, 42), (64, 6), (116, 42)], (60, 120, 80, 255)); c.e(56, 0, 72, 14, BRASS)
c.r(70, 88, 92, 100, (230, 120, 130, 255), w=1.5)
c.save('TicketBooth')

# ---- the menagerie
c = C()   # the showman's wagon: a painted living van with a chimney and steps (3x2)
c.e(14, 98, 42, 126, WOODD); c.e(86, 98, 114, 126, WOODD); c.e(22, 106, 34, 118, OAK, w=1.5); c.e(94, 106, 106, 118, OAK, w=1.5)
c.r(6, 30, 122, 108, (60, 100, 70, 255), rad=4); c.r(12, 36, 116, 102, (70, 120, 84, 255), w=1.5)
c.p([(2, 34), (64, 10), (126, 34)], (130, 40, 40, 255)); c.r(96, 2, 104, 22, IRON)
c.r(20, 48, 46, 76, (240, 220, 140, 255), w=2); c.r(82, 48, 108, 76, (240, 220, 140, 255), w=2)
c.r(54, 50, 74, 106, (130, 40, 40, 255), w=2); c.e(68, 76, 72, 80, BRASS, w=0)
for x in range(14, 116, 10): c.e(x, 88, x + 6, 94, BRASSL, w=0)
c.save('ShowmansWagon')
c = C()   # a bale of straw, its strings cut, straw coming out of it
c.r(10, 34, 118, 110, STRAW, rad=6); c.r(10, 34, 118, 52, (236, 210, 130, 255), rad=6)
for x in (40, 88): c.l([(x, 34), (x, 110)], (120, 90, 50, 255), 3)
rng = random.Random(2)
for k in range(30): x, y = rng.uniform(14, 114), rng.uniform(56, 106); c.l([(x, y), (x + rng.uniform(-8, 8), y + rng.uniform(-6, 6))], STRAWD, 1.5)
for k in range(10): x = rng.uniform(4, 124); c.l([(x, 114), (x + rng.uniform(-10, 10), 124)], STRAW, 2)
c.save('StrawBale')
c = C()   # a water trough: a long wooden trough on legs, green water in it
c.l([(20, 90), (16, 122)], WOODD, 6); c.l([(108, 90), (112, 122)], WOODD, 6)
c.p([(4, 46), (124, 46), (114, 96), (14, 96)], OAK); c.p([(14, 52), (114, 52), (110, 66), (18, 66)], (70, 110, 90, 255), w=1.5)
c.l([(4, 46), (124, 46)], WOODD, 4)
for x in (30, 64, 98): c.l([(x, 70), (x, 92)], (130, 90, 56, 255), 2)
c.save('WaterTrough')
print('drawn')
