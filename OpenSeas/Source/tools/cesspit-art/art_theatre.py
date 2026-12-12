# The drowned theatre's own pieces (round 15 of the perfect cesspit): red velvet seats, the great hanging curtain, a gilt
# box, the ghost light (dark by day, lit at night), the box office and the interval bar.
#   python art_theatre.py "<...>/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *

RED = (150, 30, 44, 255); REDD = (96, 16, 30, 255); REDL = (196, 62, 70, 255)
GILT = (222, 178, 74, 255); GILTD = (160, 118, 40, 255); GILTL = (250, 222, 140, 255)
WOOD = (92, 58, 36, 255); BRASS = (200, 160, 80, 255); GLASS = (220, 236, 240, 200)
CREAM = (236, 226, 200, 255); IRON = (60, 62, 70, 255)

def seats():
    c = C()
    for i in range(3):
        x = 8 + i * 40
        c.r(x, 30, x + 34, 96, REDD, rad=8)            # the back
        c.r(x + 3, 34, x + 31, 70, RED, ol=None, w=0, rad=6)
        c.l([(x + 8, 40), (x + 8, 66)], REDL, 3)
        c.r(x + 2, 78, x + 32, 104, RED, rad=5)        # the seat, tipped down
        c.e(x + 13, 42, x + 21, 50, GILT, w=2)          # its brass number
        c.r(x - 2, 66, x + 2, 112, GILTD, w=2)          # the arm
    c.r(118, 66, 122, 112, GILTD, w=2)
    c.save('TheatreSeats')

def curtain():
    c = C()
    c.r(4, 4, 124, 18, GILT, rad=3)                      # the pelmet
    for k in range(6): c.e(8 + k * 20, 12, 22 + k * 20, 28, GILTD, w=2)
    c.p([(10, 18), (64, 18), (60, 70), (38, 112), (22, 124), (10, 124)], RED, w=3)   # gathered back, left
    c.p([(118, 18), (64, 18), (68, 70), (90, 112), (106, 124), (118, 124)], RED, w=3)
    for x in (20, 32, 44): c.l([(x, 22), (x - 4, 118)], REDD, 3)
    for x in (108, 96, 84): c.l([(x, 22), (x + 4, 118)], REDD, 3)
    for x0, x1 in ((24, 46), (82, 104)):                 # tie-backs and tassels
        c.l([(x0, 84), (x1, 78)], GILT, 5)
        c.p([(x1 - 4, 78), (x1 + 6, 78), (x1 + 8, 100), (x1 - 6, 100)], GILT, w=2)
    c.save('StageCurtain')

def box():
    c = C()
    c.r(8, 8, 120, 34, RED, rad=4)                       # the box's curtains, half drawn
    c.p([(8, 8), (36, 8), (24, 62), (8, 70)], REDD, w=2); c.p([(120, 8), (92, 8), (104, 62), (120, 70)], REDD, w=2)
    c.p([(6, 64), (122, 64), (114, 116), (14, 116)], GILT, w=3)    # the gilt front, curved out
    for x in range(22, 110, 14): c.e(x, 76, x + 10, 104, GILTD, w=2)
    c.l([(10, 66), (118, 66)], GILTL, 3)
    c.e(52, 40, 76, 62, (40, 30, 34, 255), w=2)          # a chair back, inside
    c.e(56, 86, 72, 102, GILTL, w=2)                      # the cartouche
    c.save('TheatreBox')

def ghost(lit):
    c = C()
    if lit:
        c.e(30, 6, 98, 74, (255, 244, 200, 60), ol=None, w=0)
        c.e(42, 18, 86, 62, (255, 248, 210, 110), ol=None, w=0)
    c.l([(64, 56), (64, 112)], IRON, 5)                   # the stand
    for dx in (-26, 0, 26): c.l([(64, 108), (64 + dx, 124)], IRON, 4)
    c.l([(46, 30), (82, 30), (78, 56), (50, 56)], IRON, 3)   # the wire cage
    c.l([(46, 30), (64, 20), (82, 30)], IRON, 3)
    c.e(52, 26, 76, 52, (255, 250, 220, 255) if lit else (150, 150, 140, 255), w=2)
    if lit: c.e(58, 32, 68, 42, (255, 255, 255, 255), ol=None, w=0)
    c.save('GhostLight' if lit else 'GhostLightDark')

def box_office():
    c = C()
    c.r(10, 20, 118, 118, WOOD, rad=4)
    c.p([(4, 22), (64, 4), (124, 22)], GILT, w=3)
    c.r(24, 30, 104, 78, GLASS, w=3)                      # the window
    c.e(54, 64, 74, 80, (30, 30, 34, 255), w=2)          # the speaking hole
    c.r(28, 34, 100, 44, CREAM, w=2)                      # BOX OFFICE
    for x in range(34, 96, 8): c.l([(x, 39), (x + 4, 39)], RED, 2)
    c.r(18, 84, 110, 96, BRASS, w=2)                      # the brass ledge, tickets on it
    for x in (30, 48, 66): c.r(x, 86, x + 12, 94, (230, 190, 120, 255), w=1)
    c.save('BoxOffice')

def interval_bar():
    c = C()
    c.r(4, 50, 124, 112, WOOD, rad=4)                     # the counter
    c.r(4, 46, 124, 58, BRASS, w=2)
    for x in (10, 34, 58): c.r(x, 22, x + 18, 48, CREAM, w=2); c.r(x + 2, 22, x + 16, 30, (230, 200, 220, 255), ol=None, w=0)   # ice-cream tubs
    for x in (86, 102):                                     # glasses and a bottle
        c.p([(x, 20), (x + 12, 20), (x + 8, 42), (x + 4, 42)], GLASS, w=2)
    c.r(112, 10, 120, 44, (60, 110, 70, 255), w=2)
    for x in range(14, 118, 20): c.l([(x, 64), (x, 104)], (70, 42, 26, 255), 2)
    c.save('IntervalBar')

seats(); curtain(); box(); ghost(False); ghost(True); box_office(); interval_bar()
print('ok')
