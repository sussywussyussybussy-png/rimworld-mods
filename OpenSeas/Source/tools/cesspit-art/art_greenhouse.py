# The drowned greenhouse's garden, gone on growing in the deep and gone strange (the user, 12 Dec: "actual alien plants
# that are harvestable"): lantern tomatoes on their canes, pearl beans up their wigwams, brine marrows sprawled in the beds;
# and what they give.
#   python art_greenhouse.py "<...>/Textures/OpenSeas/Cesspit"     (plants go in Features/, crops beside it)
import sys, os
sys.argv[1] = os.path.join(sys.argv[1], 'Features'); ROOT = os.path.dirname(sys.argv[1])
from furniture_base import *
import furniture_base as fb

LEAF = (46, 96, 70, 255); LEAFD = (30, 70, 52, 255); CANE = (170, 140, 92, 255)
GLOW = (214, 246, 150, 255); GLOWC = (250, 255, 214, 255); HALO = (200, 255, 160, 70)
PEARL = (236, 240, 246, 255); PEARLS = (196, 214, 230, 255); POD = (96, 150, 140, 255)
MARROW = (120, 150, 160, 255); STRIPE = (80, 104, 118, 255); SALT = (232, 236, 236, 255)

def leaf(c, x, y, a, b, f=LEAF):
    c.p([(x, y), (x + a, y - b), (x + 2 * a, y), (x + a, y + b)], f, w=2)

def lantern_tomato():
    c = C()
    c.l([(64, 124), (64, 6)], CANE, 4); c.l([(46, 124), (52, 20)], CANE, 3); c.l([(82, 124), (76, 20)], CANE, 3)
    pts = [(64, 120), (58, 100), (70, 82), (56, 62), (72, 44), (60, 26), (66, 10)]
    c.l(pts, LEAFD, 5)
    for i, (x, y) in enumerate(pts[1:-1]):
        s = -1 if i % 2 else 1
        leaf(c, x, y, 13 * s, 7); leaf(c, x - 4 * s, y + 8, 10 * s, 5, LEAFD)
    for x, y, r in [(44, 70, 10), (84, 56, 11), (48, 36, 9), (82, 92, 10), (40, 98, 8)]:
        c.e(x - r - 6, y - r - 6, x + r + 6, y + r + 6, HALO, ol=None, w=0)
        c.e(x - r, y - r, x + r, y + r, GLOW, w=2)
        c.e(x - r // 2, y - r // 2, x + 1, y + 1, GLOWC, ol=None, w=0)
        c.l([(x, y - r), (x + 2, y - r - 5)], LEAFD, 2)
    c.save('LanternTomato')

def pearl_bean():
    c = C()
    for x0 in (20, 64, 108): c.l([(x0, 124), (64, 8)], CANE, 3)
    c.l([(58, 12), (70, 12)], (120, 90, 60, 255), 3)
    for side in (-1, 1):
        pts = [(64 + side * 40, 120), (64 + side * 34, 100), (64 + side * 26, 76), (64 + side * 18, 52), (64 + side * 10, 28)]
        c.l(pts, (70, 120, 110, 255), 4)
        for i, (x, y) in enumerate(pts[:-1]):
            leaf(c, x, y - 6, 9 * side, 6, (78, 132, 120, 255))
            px, py = x - side * 14, y + 4
            c.p([(px, py), (px + 6, py + 26), (px - 2, py + 28), (px - 8, py + 2)], POD, w=2)
            for k in range(3): c.e(px - 3, py + 6 + 7 * k, px + 3, py + 12 + 7 * k, PEARL, w=1)
    c.save('PearlBean')

def brine_marrow():
    c = C()
    for x, y, a, b in [(14, 40, 22, 16), (70, 28, 24, 18), (20, 92, 24, 16), (78, 96, 22, 14), (44, 14, 18, 12)]:
        c.e(x, y - b, x + 2 * a, y + b, LEAF, w=2); c.l([(x + 4, y), (x + 2 * a - 4, y)], LEAFD, 2)
        for k in range(3): c.e(x + 8 + 10 * k, y - 4, x + 12 + 10 * k, y, SALT, ol=None, w=0)
    c.l([(30, 40), (64, 64), (94, 28)], LEAFD, 4); c.l([(40, 92), (64, 64), (96, 96)], LEAFD, 4)
    c.e(30, 50, 100, 84, MARROW, w=3)
    for x in range(40, 96, 10): c.l([(x, 52), (x + 2, 82)], STRIPE, 3)
    c.e(36, 54, 60, 64, (170, 196, 204, 255), ol=None, w=0)
    c.l([(98, 66), (108, 60)], LEAFD, 4)
    c.save('BrineMarrow')

lantern_tomato(); pearl_bean(); brine_marrow()

# the crops, beside Features/
fb.OUT = ROOT
c = C()
for x, y, r in [(40, 76, 20), (84, 74, 20), (62, 44, 20)]:
    c.e(x - r - 8, y - r - 8, x + r + 8, y + r + 8, HALO, ol=None, w=0)
    c.e(x - r, y - r, x + r, y + r, GLOW, w=3); c.e(x - r // 2, y - r // 2, x + 2, y + 2, GLOWC, ol=None, w=0)
    c.p([(x - 6, y - r + 2), (x, y - r - 6), (x + 6, y - r + 2)], LEAFD, w=2)
c.save('PitLanternTomatoes')
c = C()
c.p([(24, 96), (40, 30), (54, 34), (42, 100)], POD, w=3); c.p([(78, 100), (98, 36), (110, 42), (92, 104)], POD, w=3)
for x, y in [(52, 70), (66, 64), (60, 82), (76, 76), (70, 92), (86, 88), (48, 90), (62, 100)]:
    c.e(x - 8, y - 6, x + 8, y + 6, PEARL, w=2); c.e(x - 4, y - 3, x, y, (255, 255, 255, 255), ol=None, w=0)
c.save('PitPearlBeans')
c = C()
c.e(14, 34, 116, 94, MARROW, w=3)
for x in range(26, 108, 12): c.l([(x, 38), (x + 3, 90)], STRIPE, 3)
c.e(24, 42, 60, 56, (170, 196, 204, 255), ol=None, w=0)
for x, y in [(40, 70), (70, 50), (90, 76)]: c.e(x, y, x + 6, y + 5, SALT, ol=None, w=0)
c.l([(114, 62), (124, 54)], LEAFD, 5)
c.save('PitBrineMarrow')
print('ok')
