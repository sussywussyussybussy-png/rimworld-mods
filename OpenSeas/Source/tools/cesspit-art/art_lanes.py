# The drowned bowling alley's back of house and bar (round 19 of the perfect cesspit): the pinsetter machine behind the
# pins, the lane bar, and the sign over the doors, dark by day and lit at night.
#   python art_lanes.py "<...>/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *

STEEL = (120, 128, 136, 255); STEELD = (74, 80, 88, 255); RED = (196, 40, 48, 255); CREAM = (240, 230, 206, 255)
WOOD = (150, 100, 56, 255); WOODD = (100, 64, 34, 255); NEON = (255, 80, 160, 255); NEONB = (120, 230, 255, 255)

def pinsetter():
    c = C()
    c.r(6, 20, 122, 120, STEELD, rad=4)
    c.r(12, 26, 116, 66, STEEL, w=2)                                   # the deck that lowers the pins
    for i, (x, y) in enumerate([(64, 34), (54, 42), (74, 42), (44, 50), (64, 50), (84, 50)]):
        c.e(x - 5, y - 5, x + 5, y + 5, CREAM, w=1)
    c.e(16, 70, 60, 114, (60, 64, 70, 255), ol=(40, 42, 46, 255), w=3)  # the turret wheel
    for a in range(0, 360, 45):
        import math; c.l([(38, 92), (38 + 18 * math.cos(math.radians(a)), 92 + 18 * math.sin(math.radians(a)))], STEEL, 2)
    c.r(70, 74, 114, 112, (40, 44, 50, 255), w=2)                       # the motor housing
    c.l([(74, 84), (110, 84)], RED, 3); c.l([(74, 96), (110, 96)], RED, 3)
    c.save('Pinsetter')

def lane_bar():
    c = C()
    c.r(4, 56, 124, 122, WOODD, rad=3); c.r(4, 50, 124, 62, WOOD, w=2)   # the counter and its top
    for x in (14, 26, 38):                                                # the beer taps
        c.l([(x, 50), (x, 28)], (200, 200, 210, 255), 4); c.r(x - 4, 18, x + 4, 30, RED, w=1)
    c.r(52, 30, 76, 50, (200, 60, 40, 255), w=2); c.l([(54, 40), (74, 40)], (230, 180, 70, 255), 4)   # a hot dog on its paper
    c.p([(86, 50), (110, 50), (106, 22), (90, 22)], (255, 255, 250, 255), w=2)                         # a pitcher
    c.r(90, 30, 106, 48, (230, 170, 50, 220), ol=None, w=0)
    for x in (16, 52, 88):                                                # the stools
        c.e(x, 100, x + 22, 122, RED, ol=(110, 20, 26, 255), w=2)
    c.save('LaneBar')

def sign(lit):
    c = C()
    if lit: c.e(0, 0, 128, 128, (255, 120, 200, 60), ol=None, w=0)
    c.r(8, 16, 120, 112, (24, 24, 34, 255), rad=8, ol=(70, 70, 90, 255), w=3)
    pin = NEON if lit else (110, 60, 90, 255); ball = NEONB if lit else (60, 90, 110, 255)
    c.e(34, 26, 50, 42, None, ol=pin, w=4)                                # a pin in neon tube
    c.p([(36, 42), (48, 42), (54, 70), (52, 98), (32, 98), (30, 70)], None, ol=pin, w=4)
    c.e(62, 62, 98, 98, None, ol=ball, w=4)                               # the ball rolling at it
    for (x, y) in ((74, 72), (84, 72), (78, 82)): c.e(x - 3, y - 3, x + 3, y + 3, ball, ol=None, w=0)
    c.l([(100, 80), (114, 80)], ball, 3); c.l([(102, 88), (116, 88)], ball, 3)
    c.save('BowlingSignLit' if lit else 'BowlingSign')

pinsetter(); lane_bar(); sign(False); sign(True)
print('ok')
