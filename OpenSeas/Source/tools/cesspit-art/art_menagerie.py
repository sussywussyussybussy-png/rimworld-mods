# The drowned menagerie (round 32 of the perfect cesspit): the naphtha flares on their poles round the cages, dark by day
# and flaring at night, the showmen's cook fire between the vans, and the keepers' feed barrow.
#   python art_menagerie.py "<...>/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *

IRON = (54, 54, 60, 255); WOOD = (124, 82, 46, 255); WOODD = (84, 52, 28, 255); RED = (180, 50, 40, 255); GOLD = (222, 186, 90, 255)

def flare(lit):
    c = C()
    if lit:
        c.e(24, -6, 104, 74, (255, 170, 60, 70), ol=None, w=0)
        c.p([(64, 4), (52, 34), (60, 30), (64, 44), (68, 30), (76, 34)], (255, 200, 80, 255), w=1)
        c.p([(64, 18), (58, 36), (64, 32), (70, 36)], (255, 240, 180, 255), ol=None, w=0)
    c.r(60, 40, 68, 122, IRON, w=1)                                         # the pole
    c.r(48, 112, 80, 122, IRON, rad=2)
    c.p([(50, 36), (78, 36), (72, 48), (56, 48)], (90, 80, 70, 255), w=2)    # the burner bowl
    c.l([(64, 50), (88, 60)], IRON, 2); c.e(84, 56, 98, 74, (120, 110, 100, 255), w=1)   # the naphtha can on its arm
    c.save('NaphthaFlareLit' if lit else 'NaphthaFlare')

def cookfire():
    c = C()
    c.e(18, 64, 110, 118, (70, 60, 52, 255), w=2)                            # the ash
    for a in range(0, 360, 40):
        import math
        x = 64 + 42 * math.cos(math.radians(a)); y = 92 + 24 * math.sin(math.radians(a))
        c.e(x - 7, y - 5, x + 7, y + 5, (130, 124, 116, 255), w=1)           # the ring of stones
    c.l([(26, 104), (64, 20)], IRON, 3); c.l([(102, 104), (64, 20)], IRON, 3)   # the tripod
    c.l([(64, 20), (64, 50)], IRON, 2)
    c.e(44, 46, 84, 80, (40, 40, 44, 255), w=2); c.r(46, 46, 82, 52, (60, 60, 66, 255), w=1)   # the kettle
    for x, y in ((52, 84), (70, 88), (60, 96)): c.e(x, y, x + 10, y + 6, (255, 140, 50, 255), ol=None, w=0)
    c.save('CookFire')

def barrow():
    c = C()
    c.p([(18, 30), (110, 30), (100, 84), (28, 84)], WOOD, w=2)
    for y in (44, 58, 72): c.l([(24, y), (104, y)], WOODD, 1)
    c.e(44, 70, 84, 110, IRON, w=2); c.e(56, 82, 72, 98, WOODD, w=1)         # the wheel
    c.l([(18, 30), (4, 16)], WOODD, 4); c.l([(110, 30), (124, 16)], WOODD, 4)
    for x in (30, 52, 74, 92):
        c.e(x - 2, 14, x + 16, 36, (200, 170, 90, 255), w=1)                  # the hay and the bran sacks
    c.r(56, 12, 72, 30, RED, rad=2)
    c.save('FeedBarrow')

flare(False); flare(True); cookfire(); barrow()
print('ok')
