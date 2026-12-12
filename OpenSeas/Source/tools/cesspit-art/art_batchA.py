# Batch A furniture: railway station, lighthouse, department store, planetarium.
#   python art_batchA.py "<...>/Source/staged/files/Textures/OpenSeas/Cesspit/Features"
import math, random
from furniture_base import *
BRASS = (200, 164, 76, 255); BRASSD = (150, 118, 50, 255); BRASSL = (232, 204, 120, 255); IRON = (60, 62, 68, 255)
IRONL = (90, 94, 102, 255); GREEN = (70, 120, 96, 255); GREEND = (46, 84, 66, 255); RED = (176, 52, 48, 255)
MAHOG = (112, 52, 36, 255); MAHOGD = (78, 34, 24, 255); GLASS = (170, 214, 220, 150); GLASSL = (214, 240, 244, 200)
PAPER = (226, 220, 200, 255); NAVY = (36, 44, 80, 255); PLUSH = (52, 58, 110, 255); PLUSHD = (36, 40, 80, 255)

# ---- the railway station
c = C()   # the great station clock on its iron pillar, stopped at a quarter to
c.r(56, 86, 72, 124, IRON); c.r(46, 116, 82, 124, IRON)
c.e(14, 6, 114, 106, GREEN, w=4); c.e(22, 14, 106, 98, MILK, w=2)
for k in range(12):
    a = k * math.pi / 6
    r0 = 34 if k % 3 else 30
    c.l([(64 + math.cos(a) * r0, 56 + math.sin(a) * r0), (64 + math.cos(a) * 39, 56 + math.sin(a) * 39)], IRON, 3 if k % 3 == 0 else 1.5)
c.l([(64, 56), (40, 56)], IRON, 4)            # the hour hand, near nine: a quarter to
c.l([(64, 56), (36, 54)], IRON, 2.5)          # the minute hand on the nine
c.e(60, 52, 68, 60, BRASS, w=1.5)
c.save('StationClock')
c = C()   # a porter's luggage trolley, two iron wheels, trunks and a hatbox on it
c.l([(18, 20), (24, 112)], IRON, 5); c.l([(18, 20), (8, 14)], IRON, 4)
c.r(22, 104, 120, 112, IRONL); c.e(84, 102, 108, 126, IRON); c.e(90, 108, 102, 120, IRONL, w=1.5)
c.r(30, 64, 104, 104, (120, 80, 50, 255), rad=3); c.l([(30, 84), (104, 84)], (90, 60, 40, 255), 2); c.r(58, 58, 76, 64, BRASSD, w=1.5)
c.r(36, 34, 92, 64, (60, 80, 110, 255), rad=3); c.l([(64, 34), (64, 64)], (40, 54, 80, 255), 2)
c.e(52, 14, 84, 36, (200, 170, 150, 255)); c.l([(54, 24), (82, 24)], RED, 2)
c.r(96, 74, 108, 82, PAPER, w=1); c.l([(96, 78), (90, 72)], (120, 100, 80, 255), 1)
c.save('LuggageTrolley')
c = C()   # the tea room's counter, its roller shutter pulled down and padlocked, a sign hung on it
c.r(4, 14, 124, 30, MAHOG, rad=2); c.r(8, 18, 120, 26, (200, 190, 150, 255), w=1)
c.r(8, 30, 120, 118, (150, 154, 150, 255))
for y in range(34, 116, 6): c.l([(10, y), (118, y)], (110, 114, 112, 255), 1.5)
c.r(4, 116, 124, 124, MAHOGD)
c.r(54, 104, 74, 112, IRON, w=1.5); c.e(58, 96, 70, 108, None, ol=IRON, w=2.5)
c.l([(48, 44), (64, 34), (80, 44)], (120, 100, 80, 255), 1.5); c.r(40, 44, 88, 66, PAPER, w=1.5)
c.l([(46, 52), (82, 52)], (110, 100, 90, 255), 1.5); c.l([(46, 58), (74, 58)], (110, 100, 90, 255), 1.5)
c.save('TeaShutter')
c = C()   # a tea room table, closed: its chairs upturned on it, legs in the air, a sugar bowl left
c.e(14, 50, 114, 96, (236, 232, 222, 255)); c.e(20, 54, 108, 92, (246, 244, 238, 255), w=1)
c.l([(64, 92), (64, 124)], WOODD, 5); c.l([(46, 124), (82, 124)], WOODD, 4)
for sx in (-1, 1):
    x0 = 64 + sx * 6; x1 = 64 + sx * 44
    c.r(min(x0, x1), 46, max(x0, x1), 56, WOOD, rad=2)
    for lx in (x0 + sx * 6, x1 - sx * 6): c.l([(lx, 46), (lx, 12)], WOODD, 4)
c.e(56, 60, 72, 74, (120, 170, 190, 255), w=1.5)
c.save('TeaTable')

# ---- the lighthouse
c = C()   # a pane of the great lamp's lantern: diamond-latticed glass in a bronze frame, the light behind it
c.r(16, 4, 112, 124, (255, 236, 170, 120), ol=BRASSD, w=6)
for k in range(-4, 6):
    c.l([(16, 4 + k * 24), (112, 4 + k * 24 + 96)], BRASSD, 2); c.l([(112, 4 + k * 24), (16, 4 + k * 24 + 96)], BRASSD, 2)
c.r(16, 4, 112, 124, None, ol=BRASSD, w=6)
c.e(44, 40, 84, 80, (255, 246, 200, 200), ol=None, w=0)
c.save('LanternPane')
c = C()   # the fog horn: a great flared trumpet on its iron housing, painted red once
c.r(14, 76, 70, 122, IRON, rad=3); c.r(20, 82, 64, 116, IRONL, w=1.5)
c.p([(54, 72), (60, 54), (118, 10), (124, 64), (66, 88)], RED); c.p([(110, 8), (124, 64), (118, 66), (104, 12)], (130, 36, 32, 255), w=1.5)
c.l([(36, 76), (36, 60)], BRASS, 4); c.e(30, 52, 42, 62, BRASS, w=1.5)
c.save('Foghorn')
c = C()   # the oil store: paraffin cans and a drum for the lamp, a funnel on top
for i, x in enumerate((8, 44)):
    c.r(x, 52, x + 32, 120, (190, 60, 50, 255) if i == 0 else (60, 110, 80, 255), rad=3); c.r(x + 10, 44, x + 22, 52, IRON); c.l([(x + 4, 64), (x + 28, 64)], IRONL, 2)
c.e(80, 34, 122, 50, IRONL); c.r(80, 42, 122, 116, (110, 120, 130, 255)); c.e(80, 108, 122, 124, IRONL)
for y in (62, 90): c.l([(80, y), (122, y)], IRON, 2)
c.p([(90, 18), (112, 18), (104, 34), (98, 34)], (170, 176, 180, 255), w=2)
c.save('OilCans')
c = C()   # the keeper's desk: the log open, a lamp, a barometer on the wall over it, a mug
c.l([(16, 84), (16, 122)], WOODD, 6); c.l([(112, 84), (112, 122)], WOODD, 6)
c.r(6, 68, 122, 88, WOOD, rad=2)
c.p([(34, 78), (58, 72), (60, 84), (34, 84)], PAPER, w=1.5); c.p([(60, 72), (84, 78), (84, 84), (60, 84)], PAPER, w=1.5)
c.e(56, 6, 96, 46, WOOD); c.e(62, 12, 90, 40, MILK, w=1.5); c.l([(76, 26), (84, 16)], IRON, 2)
c.l([(100, 70), (100, 50)], BRASS, 3); c.e(92, 40, 108, 54, (255, 220, 140, 255)); c.r(18, 60, 30, 72, (200, 200, 210, 255), w=1.5)
c.save('KeepersDesk')

# ---- the department store
c = C()   # a glass counter on a mahogany base: gloves, scent bottles, a hat pin laid out under the glass
c.r(4, 44, 124, 122, MAHOG, rad=2); c.r(10, 92, 118, 116, MAHOGD, w=1.5)
c.r(8, 46, 120, 90, GLASS, ol=BRASSD, w=2.5)
c.e(18, 64, 32, 84, (220, 180, 200, 255), w=1.5); c.r(22, 58, 28, 64, BRASS, w=1)
c.e(38, 68, 50, 84, (170, 200, 230, 255), w=1.5); c.r(42, 62, 46, 68, BRASS, w=1)
c.p([(60, 84), (62, 64), (72, 64), (76, 84)], (240, 236, 220, 255), w=1.5); c.p([(80, 84), (82, 66), (92, 66), (96, 84)], (60, 50, 50, 255), w=1.5)
c.l([(100, 82), (116, 64)], BRASS, 1.5); c.e(114, 60, 120, 66, (220, 80, 120, 255), w=1)
c.l([(10, 50), (118, 50)], GLASSL, 2)
c.save('GlassCounter')
c = C()   # a brass rail of coats on hangers: tweed, camel, a fur, a black one with velvet collar
c.l([(10, 20), (118, 20)], BRASS, 5); c.l([(14, 20), (14, 120)], BRASS, 4); c.l([(114, 20), (114, 120)], BRASS, 4)
c.l([(4, 122), (24, 122)], BRASSD, 4); c.l([(104, 122), (124, 122)], BRASSD, 4)
cols = [(120, 100, 70, 255), (190, 150, 100, 255), (110, 80, 60, 255), (40, 40, 46, 255), (80, 90, 70, 255)]
for i, col in enumerate(cols):
    x = 22 + i * 18
    c.l([(x + 8, 20), (x + 8, 28)], IRON, 2)
    c.p([(x, 32), (x + 16, 32), (x + 20, 104), (x - 4, 104)], col, w=2)
    c.l([(x + 8, 34), (x + 8, 100)], (0, 0, 0, 60), 1.5)
c.save('CoatRail')
c = C()   # a bentwood hat stand hung with hats: a bowler, a cloche, a boater
c.l([(64, 14), (64, 116)], WOODD, 6); c.l([(40, 124), (64, 108), (88, 124)], WOODD, 5)
for sx in (-1, 1):
    c.l([(64, 30), (64 + sx * 26, 22)], WOODD, 4); c.l([(64, 56), (64 + sx * 22, 48)], WOODD, 4)
c.e(24, 10, 52, 28, (40, 40, 44, 255)); c.e(18, 22, 58, 30, (40, 40, 44, 255))
c.e(78, 34, 104, 54, (180, 120, 140, 255)); c.l([(78, 48), (104, 48)], (120, 70, 90, 255), 2)
c.e(20, 44, 60, 54, (226, 200, 140, 255)); c.r(30, 34, 50, 48, (226, 200, 140, 255), w=2); c.l([(30, 44), (50, 44)], NAVY, 3)
c.save('HatStand')
c = C()   # a dressmaker's mannequin in a frock, no head, on a turned stand
c.l([(64, 96), (64, 120)], WOODD, 5); c.l([(44, 124), (84, 124)], WOODD, 4)
c.e(54, 4, 74, 14, WOODD)
c.p([(44, 14), (84, 14), (78, 46), (88, 96), (40, 96), (50, 46)], (90, 130, 150, 255))
c.l([(50, 46), (78, 46)], (60, 90, 110, 255), 2); c.e(60, 24, 68, 32, (240, 236, 220, 255), w=1)
c.r(96, 70, 120, 84, PAPER, w=1); c.l([(96, 77), (86, 60)], (120, 100, 80, 255), 1)
c.save('Mannequin')
c = C()   # the grand staircase from above: wide marble steps with a red runner, brass rods, a balustrade each side
c.r(6, 4, 122, 124, (226, 222, 212, 255))
for y in range(10, 124, 9): c.l([(16, y), (112, y)], (180, 176, 166, 255), 2)
c.r(40, 4, 88, 124, (150, 40, 44, 255), w=1.5)
for y in range(10, 124, 9): c.l([(38, y), (90, y)], BRASS, 1.5)
for x in (6, 110):
    c.r(x, 4, x + 12, 124, (240, 236, 226, 255))
    for y in range(8, 124, 8): c.e(x + 2, y, x + 10, y + 6, (200, 196, 186, 255), w=1)
c.e(0, 108, 22, 128, (240, 236, 226, 255)); c.e(106, 108, 128, 128, (240, 236, 226, 255))
c.save('GrandStair')
c = C()   # the lift: a brass lattice gate drawn across, the car stopped between floors, its dial over it
c.r(8, 24, 120, 124, (60, 54, 50, 255))
c.r(14, 30, 114, 74, (180, 150, 100, 255), w=1.5); c.r(14, 74, 114, 124, (20, 20, 24, 255), w=1)
for i in range(5):
    for j in range(4):
        x0, y0 = 14 + i * 20, 30 + j * 23.5
        c.l([(x0, y0), (x0 + 20, y0 + 23.5)], BRASS, 2); c.l([(x0 + 20, y0), (x0, y0 + 23.5)], BRASS, 2)
c.r(8, 24, 120, 124, None, ol=BRASSD, w=5)
c.e(44, 2, 84, 26, BRASS); c.e(48, 6, 80, 22, MILK, w=1); c.l([(64, 22), (54, 10)], IRON, 2)
c.save('LiftGate')

# ---- the planetarium
c = C()   # a short row of tip-up seats in blue plush, one tipped down as if somebody were sitting in it
for i in range(3):
    x = 6 + i * 40
    c.r(x, 20, x + 36, 76, PLUSH, rad=6); c.r(x + 4, 26, x + 32, 70, PLUSHD, w=1.5, rad=4)
    if i == 1: c.r(x + 2, 76, x + 34, 112, PLUSH, rad=4)
    else: c.r(x + 4, 76, x + 32, 88, PLUSHD, rad=3)
    c.l([(x + 2, 76), (x + 2, 122)], IRON, 4)
c.l([(124, 76), (124, 122)], IRON, 4); c.l([(4, 122), (124, 122)], IRONL, 3)
for i in range(3): c.e(18 + i * 40, 10, 26 + i * 40, 18, BRASS, w=1)
c.save('DomeSeats')
c = C()   # an orrery on its table: brass rings and arms, a gilt sun, planets on wires, still going round
c.r(20, 104, 108, 112, WOOD); c.l([(30, 112), (30, 126)], WOODD, 4); c.l([(98, 112), (98, 126)], WOODD, 4)
c.l([(64, 104), (64, 60)], BRASSD, 5)
c.e(14, 44, 114, 76, None, ol=BRASSD, w=2); c.e(30, 50, 98, 70, None, ol=BRASS, w=2); c.e(44, 54, 84, 66, None, ol=BRASS, w=1.5)
c.e(52, 46, 76, 70, (255, 200, 80, 255)); c.e(56, 50, 66, 58, (255, 236, 160, 255), w=0)
for x, y, r, col in ((16, 58, 6, (90, 140, 200, 255)), (96, 66, 5, (200, 90, 60, 255)), (40, 66, 4, (200, 200, 190, 255)), (108, 50, 8, (210, 180, 120, 255))):
    c.e(x - r, y - r, x + r, y + r, col, w=1.5)
c.e(100, 46, 116, 54, None, ol=(200, 170, 110, 255), w=1.5)
c.save('Orrery')
c = C()   # the lecturer's console: a sloping desk of dials and switches, a little lamp, a pointer
c.p([(6, 50), (122, 50), (114, 96), (14, 96)], (54, 58, 66, 255)); c.r(10, 96, 118, 122, (40, 44, 50, 255))
for i in range(5):
    x = 20 + i * 20
    c.e(x - 7, 56, x + 7, 70, MILK, w=1.5); c.l([(x, 63), (x + 4, 58)], IRON, 1.5)
    c.r(x - 4, 78, x + 4, 88, (200, 60, 50, 255) if i % 2 else (230, 200, 80, 255), w=1)
c.l([(100, 50), (100, 26)], BRASS, 3); c.p([(88, 28), (112, 28), (106, 16), (94, 16)], GREEN); c.e(96, 26, 104, 32, (255, 230, 150, 255), w=0)
c.l([(14, 46), (70, 20)], WOODD, 2.5)
c.save('ProjectorConsole')
