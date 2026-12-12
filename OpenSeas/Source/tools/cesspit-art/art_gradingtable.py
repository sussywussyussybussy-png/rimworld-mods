# Round 58 of the perfect cesspit: the egg orchard's packing shed had the post office's sorting table (heaped with
# letters). Its own piece: a grading table, trays of eggs in jelly graded by size, a candling lamp (a tin box with a hole
# lit from inside, to hold an egg against and see what is in it), and a little balance.
#   python art_gradingtable.py "<...>/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *

WOOD = (150, 108, 66, 255); DARK = (60, 44, 30, 255); EGG = (238, 226, 206, 255); JELLY = (214, 190, 196, 255)

c = C()
c.r(8, 22, 120, 108, WOOD, ol=DARK, w=3, rad=3)                                   # the table top
for y in (40, 70, 100): c.l([(10, y - 4), (118, y - 4)], (132, 94, 58, 255), 1)    # the planks
# three trays, the eggs in them smaller tray by tray
for t, (x0, r) in enumerate(((14, 7), (50, 5.5), (82, 4))):
    c.r(x0, 30, x0 + 30, 70, (196, 168, 120, 255), ol=DARK, w=1.5, rad=2)
    n = 2 if r > 6 else 3
    for i in range(n):
        for j in range(3):
            ex = x0 + 15 + (i - (n - 1) / 2) * (r * 2 + 1.5); ey = 38 + j * 12
            c.e(ex - r - 1, ey - r - 1.5, ex + r + 1, ey + r + 1.5, JELLY, ol=JELLY, w=1)
            c.e(ex - r, ey - r * 1.25, ex + r, ey + r * 1.25, EGG, ol=(150, 130, 110, 255), w=1)
# the candling lamp: a tin box, its hole lit from inside
c.r(16, 78, 42, 102, (120, 124, 130, 255), ol=DARK, w=2, rad=2)
c.e(23, 82, 35, 94, (255, 226, 140, 255), ol=(210, 150, 60, 255), w=1.5)
c.e(26, 85, 32, 91, (255, 250, 220, 255), ol=(255, 250, 220, 255), w=1)
# the balance, an egg in one pan and weights in the other
c.l([(64, 100), (96, 100)], (170, 140, 80, 255), 3); c.l([(80, 100), (80, 84)], (170, 140, 80, 255), 3)
c.l([(66, 84), (94, 84)], (170, 140, 80, 255), 2)
c.e(60, 82, 72, 92, (206, 170, 90, 255), ol=DARK, w=1); c.e(88, 82, 100, 92, (206, 170, 90, 255), ol=DARK, w=1)
c.e(62, 78, 70, 88, EGG, ol=(150, 130, 110, 255), w=1)
c.r(91, 80, 97, 86, (110, 110, 116, 255), ol=DARK, w=1)
# the ledger of grades, a pencil on it
c.r(102, 76, 118, 104, (236, 230, 210, 255), ol=DARK, w=1)
for y in range(81, 102, 4): c.l([(104, y), (116, y)], (120, 120, 140, 255), 1)
c.l([(100, 100), (116, 84)], (196, 150, 60, 255), 2)
c.save('GradingTable')
print('ok')
