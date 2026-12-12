# The wishing floor (round 13): well-stones, a heap of coins, the fallen roof of a wishing well, a doll, an empty rope,
# and at night a lantern let down on it.
#   python art_wishes.py "<...>/Source/staged/files/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *
STONE = (150, 146, 132, 255); STONED = (112, 108, 98, 255); MOSS = (88, 110, 74, 255)
CU = (120, 160, 120, 255); CUB = (184, 120, 70, 255); AG = (70, 70, 76, 255); BR = (226, 196, 96, 255)
ROPE = (150, 120, 80, 255); WOOD = (110, 78, 48, 255); WOODL = (140, 104, 66, 255)

c = C()   # well-stones: the tumbled coping of a well, three dressed stones, curved, moss on them
for (x0, y0, x1, y1) in [(8, 30, 54, 62), (60, 20, 112, 54), (30, 70, 86, 110)]:
    c.r(x0, y0, x1, y1, STONE, rad=6); c.l([(x0 + 4, y0 + 8), (x1 - 4, y0 + 8)], STONED, 2)
c.e(66, 22, 86, 32, MOSS, ol=None, w=0); c.e(34, 96, 50, 106, MOSS, ol=None, w=0)
c.save('WellStones')

c = C()   # a heap of coins: a low mound, copper green, silver black, brass bright
import random; random.seed(7)
c.e(10, 30, 118, 112, (96, 116, 90, 255), w=2)
for k in range(70):
    x = random.randint(20, 104); y = random.randint(40, 102)
    col = random.choice([CU, CU, CUB, AG, BR, BR])
    c.e(x - 7, y - 4, x + 7, y + 4, col, w=1)
c.save('CoinHeap')

c = C()   # the fallen roof of a wishing well: a little pitched shingle roof lying on the coins, the windlass on it
c.p([(10, 60), (64, 18), (118, 60), (118, 74), (64, 32), (10, 74)], WOODL)
for y in (40, 52, 64): c.l([(20, y + 6), (108, y + 6)], WOOD, 1.5)
c.r(14, 74, 114, 110, (124, 90, 56, 255), rad=2)
for x in range(22, 110, 12): c.l([(x, 76), (x, 108)], WOOD, 1.5)
c.r(24, 86, 104, 96, (90, 90, 96, 255), rad=4); c.l([(104, 91), (118, 91), (118, 104)], (90, 90, 96, 255), 4)
c.save('FallenWellRoof')

c = C()   # a china doll face up on the coins, her dress gone grey, one shoe
c.e(48, 12, 80, 44, (236, 222, 210, 255)); c.e(54, 24, 60, 30, (60, 60, 80, 255), ol=None, w=0); c.e(68, 24, 74, 30, (60, 60, 80, 255), ol=None, w=0)
c.p([(40, 46), (88, 46), (100, 100), (28, 100)], (150, 150, 160, 255))
c.l([(40, 52), (20, 76)], (236, 222, 210, 255), 7); c.l([(88, 52), (108, 76)], (236, 222, 210, 255), 7)
c.l([(52, 100), (50, 120)], (236, 222, 210, 255), 7); c.l([(76, 100), (78, 118)], (236, 222, 210, 255), 7)
c.e(70, 114, 86, 124, (40, 30, 30, 255))
c.save('WellDoll')

def rope(lantern):
    c = C()
    c.l([(64, 0), (64, 70 if lantern else 96)], ROPE, 4)
    c.l([(61, 10), (67, 16)], WOOD, 1.5); c.l([(61, 40), (67, 46)], WOOD, 1.5)
    if lantern:
        c.r(48, 70, 80, 78, (60, 60, 60, 255)); c.r(50, 78, 78, 112, (255, 210, 110, 255)); c.r(48, 112, 80, 120, (60, 60, 60, 255))
        c.e(58, 86, 70, 104, (255, 245, 200, 255), ol=None, w=0)
    else:
        for dx in (-6, 0, 6): c.l([(64, 96), (64 + dx, 108)], ROPE, 2)
    return c
rope(False).save('EmptyRope'); rope(True).save('RopeLantern')
print('ok')
