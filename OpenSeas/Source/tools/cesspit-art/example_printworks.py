import sys, math, random
from furniture_base import *
LEAD = (130, 134, 140, 255); INK = (24, 24, 30, 255); PAPER = (226, 220, 200, 255); IRON = (70, 72, 78, 255)
# type case: a cabinet of shallow drawers, the top one out, full of tiny lead letters
c = C()
c.r(14, 30, 114, 120, WOOD, rad=2)
for y in range(52, 118, 11): c.r(18, y, 110, y + 9, WOODD, w=1.5); c.e(60, y + 3, 68, y + 6, (196, 164, 86, 255), w=0)
c.p([(6, 8), (122, 8), (116, 48), (12, 48)], (150, 108, 70, 255))
rng = random.Random(3)
for i in range(6):
    for j in range(12):
        x, y = 14 + j * 8.6, 12 + i * 6
        c.r(x, y, x + 7, y + 5, (110, 76, 48, 255), w=0.5)
        if rng.random() < 0.7: c.e(x + 2, y + 1.5, x + 5, y + 3.5, LEAD, w=0)
c.save('TypeCase')
# ink slab and rollers: a stone slab with ink spread on it, brayers
c = C()
c.r(10, 40, 118, 104, (110, 112, 116, 255), rad=3); c.r(20, 50, 90, 94, INK, rad=2, w=1)
for k in range(4): c.l([(26, 56 + k * 10), (84, 58 + k * 10)], (60, 60, 70, 255), 2)
c.r(92, 46, 106, 98, (40, 40, 44, 255), rad=6); c.l([(99, 46), (99, 26)], WOODD, 4); c.e(93, 16, 105, 28, WOODD)
c.save('InkSlab')
# guillotine: a paper cutter with its blade up
c = C()
c.r(10, 70, 118, 116, IRON, rad=2); c.r(20, 62, 108, 72, PAPER, w=1.5)
for x in (16, 104): c.r(x, 10, x + 8, 72, IRON)
c.p([(24, 20), (104, 34), (104, 46), (24, 32)], (190, 196, 204, 255))
c.l([(60, 10), (60, 22)], IRON, 4); c.e(52, 2, 68, 14, (150, 40, 40, 255))
c.save('Guillotine')
# paper bales: stacks of soaked paper, strapped
c = C()
for k, (x, y) in enumerate(((10, 58), (62, 58), (36, 18))):
    c.r(x, y, x + 56, y + 52, PAPER if k != 1 else (214, 206, 184, 255), rad=2)
    for yy in range(y + 6, y + 50, 6): c.l([(x + 2, yy), (x + 54, yy)], (190, 182, 160, 255), 1)
    c.l([(x + 18, y), (x + 18, y + 52)], (120, 90, 60, 255), 3); c.l([(x + 38, y), (x + 38, y + 52)], (120, 90, 60, 255), 3)
c.save('PaperBales')
# the imposing stone: a stone table with the last edition half set in its iron chase
c = C()
c.r(6, 24, 122, 110, (120, 122, 126, 255), rad=3)
c.r(18, 34, 110, 100, IRON, w=2); c.r(22, 38, 106, 96, (150, 150, 156, 255), w=1)
for row in range(6):
    y = 44 + row * 8
    w = 80 if row < 4 else 40
    for x in range(26, 26 + w, 4): c.r(x, y, x + 3, y + 5, LEAD if (x + row) % 7 else INK, w=0)
c.r(60, 74, 100, 92, (150, 150, 156, 255), w=0)
c.save('ImposingStone')
