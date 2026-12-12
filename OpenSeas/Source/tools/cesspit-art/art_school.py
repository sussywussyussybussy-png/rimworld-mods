# The drowned school, round 1 of the perfect cesspit: the teacher's desk, coat pegs, the piano, the honours board,
# the globe, a dinner table, a drinking fountain, the nature table.
#   python art_school.py "<...>/Source/staged/files/Textures/OpenSeas/Cesspit/Features"
import math
from furniture_base import *
OAK = (168, 120, 74, 255); OAKD = (120, 84, 52, 255); GREEN = (60, 110, 80, 255); BRASS = (200, 164, 76, 255)
PAPER = (226, 220, 200, 255); RED = (170, 52, 48, 255); NAVY = (52, 64, 104, 255); GREY = (120, 124, 128, 255)
GOLD = (222, 190, 96, 255); BLACK = (34, 34, 38, 255); SEA = (96, 150, 186, 255); LAND = (150, 170, 100, 255)
COATS = [(120, 50, 46, 255), (50, 64, 100, 255), (96, 100, 70, 255), (130, 110, 80, 255), (80, 80, 92, 255)]

c = C()   # teacher's desk: a high oak desk with a sloped lid, the register open on it, a cane, an inkstand, a bell
c.l([(18, 90), (18, 124)], OAKD, 8); c.l([(110, 90), (110, 124)], OAKD, 8)
c.r(8, 52, 120, 94, OAK, rad=2); c.r(14, 58, 114, 88, (186, 138, 88, 255), w=1.5)
c.p([(30, 66), (62, 62), (64, 84), (30, 86)], PAPER, w=1.5); c.p([(64, 62), (96, 66), (96, 86), (64, 84)], PAPER, w=1.5)
for y in range(68, 84, 4): c.l([(34, y), (58, y - 1)], (120, 120, 140, 255), 1); c.l([(68, y - 1), (92, y)], (120, 120, 140, 255), 1)
c.l([(10, 46), (116, 30)], (150, 110, 60, 255), 3)                       # the cane
c.r(98, 70, 112, 82, BLACK, w=1.5); c.e(101, 72, 109, 78, (40, 40, 80, 255), w=1)   # inkwell
c.p([(20, 44), (30, 44), (34, 54), (16, 54)], BRASS); c.l([(25, 36), (25, 44)], OAKD, 3)   # hand bell
c.save('TeachersDesk')

c = C()   # coat pegs: a board of iron pegs along a wall, children's coats and a satchel and a cap still hanging
c.r(4, 16, 124, 30, OAK, rad=2)
for i, x in enumerate(range(14, 120, 22)):
    c.e(x - 3, 20, x + 3, 26, (60, 60, 66, 255), w=1)
    col = COATS[i % len(COATS)]
    if i == 2: c.r(x - 9, 30, x + 9, 52, (110, 80, 50, 255), rad=3); c.l([(x - 6, 24), (x + 6, 34)], (90, 60, 40, 255), 2)   # a satchel
    elif i == 4: c.e(x - 9, 28, x + 9, 40, NAVY)       # a cap
    else:
        c.p([(x - 4, 26), (x + 4, 26), (x + 12, 92), (x - 12, 92)], col)
        c.l([(x, 34), (x, 88)], OL, 1.5); c.e(x - 2, 46, x + 2, 50, BRASS, w=0.5); c.e(x - 2, 62, x + 2, 66, BRASS, w=0.5)
c.save('CoatPegs')

c = C()   # school piano: an upright piano, its lid up, a hymn book open on the rest, the stool pushed in
c.r(8, 14, 120, 80, (90, 56, 36, 255), rad=3); c.r(14, 20, 114, 46, (110, 72, 46, 255), w=1.5)
c.p([(40, 22), (62, 26), (62, 44), (40, 42)], PAPER, w=1); c.p([(64, 26), (86, 22), (86, 42), (64, 44)], PAPER, w=1)
c.r(10, 64, 118, 82, MILK, w=1.5)
for x in range(12, 118, 7): c.l([(x, 64), (x, 82)], OL, 1)
for x in range(16, 116, 7):
    if (x // 7) % 7 not in (2, 6): c.r(x, 64, x + 4, 74, BLACK, w=0.5)
c.r(40, 92, 88, 116, (90, 56, 36, 255), rad=3)
c.save('SchoolPiano')

c = C()   # honours board: a varnished board with gilt names and years, the last few lines left blank
c.r(10, 8, 118, 120, (110, 70, 40, 255), rad=4); c.r(16, 14, 112, 114, (130, 86, 50, 255), w=1.5)
c.r(30, 18, 98, 30, GOLD, w=1)
for i, y in enumerate(range(38, 108, 9)):
    if i < 6: c.l([(24, y), (78, y)], GOLD, 2); c.l([(86, y), (104, y)], GOLD, 2)
c.save('HonoursBoard')

c = C()   # school globe: a globe on a turned wooden stand, the seas a faded blue, the brass meridian
c.l([(64, 100), (64, 122)], OAKD, 6); c.r(40, 116, 88, 124, OAK, rad=2)
c.e(24, 14, 104, 94, SEA)
c.p([(40, 34), (58, 26), (66, 40), (54, 52), (44, 48)], LAND, w=1.5); c.p([(70, 50), (90, 46), (96, 66), (80, 80), (72, 66)], LAND, w=1.5)
c.p([(36, 64), (48, 60), (52, 74), (40, 78)], LAND, w=1.5)
c.d.arc([18 * 4, 8 * 4, 110 * 4, 100 * 4], 100, 340, fill=BRASS, width=12)
c.save('SchoolGlobe')

c = C()   # dinner table: a long trestle table, tin plates and beakers set out for dinner that never came
c.r(4, 40, 124, 88, (176, 140, 96, 255), rad=2)
for x in range(16, 120, 24):
    c.e(x - 8, 44, x + 8, 58, TIN, w=1.5); c.e(x - 8, 70, x + 8, 84, TIN, w=1.5)
    c.r(x + 9, 60, x + 14, 68, (210, 210, 220, 255), w=1)
c.save('DinnerTable')

c = C()   # drinking fountain: a stone bowl on a pillar, a brass push-tap, a chained tin cup
c.r(46, 50, 82, 122, (176, 172, 160, 255), rad=3)
c.e(20, 20, 108, 60, (196, 192, 180, 255)); c.e(32, 28, 96, 52, (120, 150, 170, 255), w=2)
c.l([(64, 30), (64, 18)], BRASS, 5); c.e(58, 10, 70, 20, BRASS)
c.l([(84, 54), (96, 80)], (90, 90, 96, 255), 1.5); c.r(90, 78, 104, 92, TIN, w=1.5)
c.save('DrinkingFountain')

c = C()   # nature table: a little table under a window: birds' eggs in moss, shells, a jam jar of tadpoles, a pressed leaf
c.l([(16, 96), (16, 122)], OAKD, 6); c.l([(112, 96), (112, 122)], OAKD, 6)
c.r(6, 44, 122, 98, OAK, rad=2)
c.e(14, 54, 50, 80, (90, 130, 70, 255), w=1.5)
for x, y in [(22, 60), (32, 64), (40, 58)]: c.e(x, y, x + 9, y + 12, (190, 214, 220, 255), w=1)
c.r(58, 50, 80, 84, (200, 220, 230, 160), w=1.5); c.e(64, 64, 68, 68, BLACK, w=0); c.e(72, 72, 76, 76, BLACK, w=0); c.e(62, 76, 66, 80, BLACK, w=0)
c.p([(88, 58), (110, 60), (104, 84), (90, 80)], (224, 196, 170, 255), w=1.5)
for k in range(4): c.l([(92 + k * 3, 64), (98 + k * 2, 80)], (190, 150, 120, 255), 1)
c.p([(20, 86), (44, 84), (36, 94)], (170, 110, 40, 255), w=1)
c.save('NatureTable')
print('ok')
