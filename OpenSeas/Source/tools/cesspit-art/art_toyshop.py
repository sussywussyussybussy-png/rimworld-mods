# The drowned toyshop (round 20 of the perfect cesspit): a jack-in-the-box, shut by day and sprung at night, and the
# toymaker's bench in the workshop at the back.
#   python art_toyshop.py "<...>/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *
import math

RED = (200, 50, 50, 255); BLUE = (60, 90, 190, 255); YEL = (240, 200, 60, 255); GRN = (70, 160, 90, 255)
WOOD = (176, 128, 74, 255); WOODD = (120, 82, 44, 255); STEEL = (150, 156, 164, 255); SKIN = (246, 222, 196, 255)

def box(c, y0):
    c.r(30, y0, 98, y0 + 60, RED, rad=3)
    for i, col in enumerate((YEL, BLUE, GRN)):
        c.r(36 + i * 20, y0 + 8, 50 + i * 20, y0 + 22, col, w=1)      # letter blocks painted on the side
    c.l([(98, y0 + 30), (114, y0 + 30)], STEEL, 4); c.l([(114, y0 + 22), (114, y0 + 40)], STEEL, 4)   # the crank

def jack(sprung):
    c = C()
    box(c, 60)
    if not sprung:
        c.r(26, 50, 102, 62, BLUE, rad=2)                                 # the lid, shut
        c.e(58, 44, 70, 52, YEL, w=1)
    else:
        c.p([(26, 60), (30, 46), (102, 46), (102, 60)], BLUE, w=2)       # the lid, flung back
        for k in range(5):                                                # the spring
            y = 56 - k * 8; c.l([(54, y), (74, y - 4)], STEEL, 3); c.l([(74, y - 4), (54, y - 8)], STEEL, 3)
        c.e(46, 2, 82, 34, SKIN, w=2)                                     # the jack
        c.p([(44, 10), (64, -4), (84, 10)], (220, 60, 140, 255), w=2)
        c.e(54, 12, 60, 18, (30, 30, 30, 255), ol=None, w=0); c.e(68, 12, 74, 18, (30, 30, 30, 255), ol=None, w=0)
        c.l([(54, 24), (64, 28), (74, 24)], (190, 40, 40, 255), 3)
        c.r(44, 30, 84, 36, YEL, w=1)                                     # his ruff
    c.save('JackInTheBoxSprung' if sprung else 'JackInTheBox')

def bench():
    c = C()
    c.r(2, 40, 126, 110, WOOD, rad=3); c.r(2, 36, 126, 46, WOODD)
    c.r(8, 50, 40, 80, (220, 200, 160, 255), w=2)                         # a half-carved horse's head on the block
    c.p([(14, 76), (18, 58), (30, 54), (36, 64), (28, 70), (26, 76)], (200, 150, 90, 255), w=2)
    c.e(50, 54, 76, 80, RED, w=2)                                          # a top being painted
    c.l([(63, 54), (63, 46)], WOODD, 3)
    for i, col in enumerate((RED, BLUE, YEL, GRN)): c.e(84 + i * 9, 56, 92 + i * 9, 64, col, w=1)   # the paint pots
    c.l([(84, 72), (118, 98)], STEEL, 3); c.l([(90, 98), (116, 74)], WOODD, 4)   # chisel and brush
    for x in range(10, 120, 14): c.e(x, 90, x + 8, 98, (220, 200, 150, 255), w=1)  # shavings
    c.r(6, 4, 122, 30, WOODD, w=2)                                          # the tool rack on the wall
    for x in range(14, 120, 12): c.l([(x, 8), (x, 26)], STEEL, 3)
    c.save('ToymakerBench')

jack(False); jack(True); bench()
print('ok')
