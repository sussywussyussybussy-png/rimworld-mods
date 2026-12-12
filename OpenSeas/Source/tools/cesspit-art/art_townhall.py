# The drowned town hall (round 26 of the perfect cesspit): bunting for the celebration nobody had, slack by day and at
# night strung with lit lanterns; and the glass case with the mayor's chain of office in it.
#   python art_townhall.py "<...>/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *

FLAGS = [(200, 40, 50, 255), (240, 240, 236, 255), (40, 70, 170, 255)]
GOLD = (232, 190, 70, 255); GOLDD = (170, 130, 40, 255); VELVET = (110, 20, 40, 255); GLASS = (200, 230, 240, 90)

def bunting(lit):
    c = C()
    if lit:
        for x in (20, 64, 108): c.e(x - 26, 30, x + 26, 92, (255, 220, 140, 55), ol=None, w=0)
    c.r(2, 40, 10, 126, (90, 70, 50, 255), w=1); c.r(118, 40, 126, 126, (90, 70, 50, 255), w=1)   # the poles
    for row, (y, sag) in enumerate(((44, 18), (70, 14))):
        pts = [(6 + i * 4, y + sag * (1 - ((i * 4 - 58) / 58.0) ** 2)) for i in range(30)]
        c.l(pts, (230, 220, 200, 255), 2)
        for i in range(2, 28, 3):
            x, yy = pts[i]; col = FLAGS[(i // 3 + row) % 3]
            if lit and i % 6 == 2:
                c.e(x - 5, yy, x + 5, yy + 12, (255, 200, 90, 255), ol=(180, 120, 40, 255), w=1)   # a lantern
            else:
                c.p([(x - 5, yy), (x + 5, yy), (x, yy + 14)], col, w=1)
    c.save('BuntingLit' if lit else 'Bunting')

def regalia():
    c = C()
    c.r(14, 70, 114, 124, (100, 70, 44, 255), rad=3)                       # the cabinet
    c.r(18, 18, 110, 74, VELVET, rad=2)
    import math
    pts = [(64 + 34 * math.cos(math.radians(a)), 34 + 22 * math.sin(math.radians(a))) for a in range(-20, 200, 12)]
    for (x, y) in pts: c.e(x - 4, y - 4, x + 4, y + 4, GOLD, ol=GOLDD, w=1)     # the links of the chain
    c.e(52, 52, 76, 72, GOLD, ol=GOLDD, w=2); c.e(58, 56, 70, 68, (200, 40, 50, 255), ol=None, w=0)   # the badge
    c.r(84, 50, 104, 58, GOLD, ol=GOLDD, w=1); c.e(98, 44, 108, 54, GOLD, ol=GOLDD, w=1)   # the mace, laid down
    c.r(14, 12, 114, 76, None, ol=(220, 230, 240, 255), w=3)             # the glass: its frame, and a gleam
    c.l([(22, 64), (40, 20)], (240, 250, 255, 255), 2); c.l([(30, 66), (46, 26)], (240, 250, 255, 255), 1)
    c.save('RegaliaCase')

bunting(False); bunting(True); regalia()
print('ok')
