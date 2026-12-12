# The drowned hall (round 12 of the perfect cesspit): an empty plinth, a tablet of names, a brazier (and at night, lit),
# a fallen column, the fallen head of a stone diver.
#   python art_hall.py "<...>/Source/staged/files/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *
STONE = (196, 186, 166, 255); STONED = (160, 150, 130, 255); STONEL = (216, 208, 190, 255); BRONZE = (110, 90, 60, 255)

c = C()   # an empty plinth: a stone plinth with nothing on it, the outline of two boots worn into the top
c.r(20, 20, 108, 108, STONE); c.r(28, 28, 100, 100, STONEL, w=1.5)
c.e(44, 50, 58, 80, STONED, ol=None, w=0); c.e(70, 50, 84, 80, STONED, ol=None, w=0)
c.r(36, 96, 92, 106, STONED, w=1); c.l([(42, 101), (86, 101)], (120, 110, 96, 255), 1.5)
c.save('EmptyPlinth')

c = C()   # a tablet of names: a tall stone tablet cut with names in columns, very many, very small
c.r(16, 4, 112, 124, STONE, rad=4); c.r(22, 10, 106, 118, STONEL, w=1.5)
c.e(50, 14, 78, 30, STONED, w=1)
for col in (30, 52, 74):
    for y in range(36, 112, 6): c.l([(col, y), (col + 16 - (y * 7) % 6, y)], (110, 100, 86, 255), 1.5)
c.save('NameTablet')

def brazier(lit):
    c = C()
    c.l([(30, 120), (50, 70)], BRONZE, 5); c.l([(98, 120), (78, 70)], BRONZE, 5); c.l([(64, 124), (64, 70)], BRONZE, 5)
    c.e(20, 28, 108, 84, BRONZE); c.e(28, 34, 100, 76, (60, 50, 40, 255) if not lit else (240, 120, 40, 255), w=2)
    if lit:
        c.e(40, 40, 88, 70, (255, 200, 80, 255), ol=None, w=0); c.p([(48, 54), (56, 22), (64, 46), (72, 14), (80, 52)], (255, 230, 140, 255), ol=None, w=0)
    else:
        for x, y in [(44, 52), (60, 58), (76, 50), (68, 64)]: c.e(x - 5, y - 4, x + 5, y + 4, (90, 86, 80, 255), w=0)
    return c
brazier(False).save('Brazier'); brazier(True).save('BrazierLit')

c = C()   # a fallen column: three drums of a fluted column lying where they fell, a capital beside them
for x0 in (4, 40, 76):
    c.r(x0, 44, x0 + 34, 84, STONE, rad=3)
    for y in range(50, 82, 6): c.l([(x0 + 2, y), (x0 + 32, y)], STONED, 1.5)
c.r(98, 88, 126, 120, STONEL, rad=2); c.e(102, 92, 122, 116, STONE, w=1.5)
c.save('FallenColumn')

c = C()   # the fallen head of a stone diver: a helmet of stone on its side, the face-glass cut in it, looking down
c.e(14, 14, 114, 114, STONE); c.e(24, 24, 104, 104, STONEL, w=1)
c.e(40, 40, 88, 88, STONED); c.e(48, 48, 80, 80, (90, 84, 76, 255), w=2)
for a in ((64, 14), (64, 114), (14, 64), (114, 64)): c.e(a[0] - 8, a[1] - 8, a[0] + 8, a[1] + 8, STONED, w=1.5)
c.save('StatueHead')
print('ok')
