# The drowned pigeon lofts (round 11 of the perfect cesspit): the allotments the lofts stand on. An allotment shed (and at
# night, a lantern in its window), a cold frame, a row of cabbages, rhubarb under its forcing pots, and the Homing
# Society's basketing table.
#   python art_loft.py "<...>/Source/staged/files/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *
TAR = (50, 46, 42, 255); FELT = (70, 72, 70, 255); GREENP = (90, 140, 90, 255); TERRA = (190, 100, 60, 255)

def shed(lit):
    c = C()
    c.r(10, 14, 118, 116, (120, 140, 110, 255)); c.r(10, 14, 118, 40, FELT, w=2)
    for x in range(14, 118, 10): c.l([(x, 40), (x, 114)], (100, 120, 92, 255), 1.5)
    c.r(24, 52, 54, 78, (255, 214, 130, 255) if lit else (70, 90, 100, 255), w=2); c.l([(39, 52), (39, 78)], OL, 1.5)
    c.r(70, 54, 100, 114, (100, 120, 92, 255), w=2); c.e(92, 80, 98, 86, (214, 178, 84, 255), w=1)
    c.r(16, 96, 30, 110, (180, 180, 186, 255), w=1)
    return c
shed(False).save('AllotmentShed'); shed(True).save('AllotmentShedLit')

c = C()   # a cold frame: a low brick box with glass lights propped open on a stick, seedlings in rows
c.r(6, 30, 122, 108, (150, 80, 60, 255)); c.r(14, 38, 114, 100, (90, 70, 50, 255), w=1)
for x in range(22, 110, 10):
    for y in range(46, 96, 10): c.e(x - 3, y - 3, x + 3, y + 3, (110, 170, 90, 255), w=0)
c.p([(14, 38), (64, 38), (68, 20), (18, 20)], (200, 226, 230, 150), w=2); c.l([(60, 38), (64, 24)], (150, 120, 80, 255), 2)
c.save('ColdFrame')

c = C()   # a row of cabbages, blue-green, slug-nibbled, a few gone to seed
for x in (16, 48, 80, 112):
    c.e(x - 15, 48, x + 15, 80, (90, 140, 120, 255)); c.e(x - 8, 56, x + 8, 72, (130, 180, 150, 255), w=1.5)
c.save('CabbageRow')

c = C()   # rhubarb under its forcing pots: terracotta pots with lids, and the big leaves of the one left uncovered
c.e(4, 4, 72, 72, (80, 140, 70, 255)); c.l([(38, 38), (60, 66)], (200, 60, 70, 255), 4); c.l([(38, 38), (20, 64)], (200, 60, 70, 255), 4)
for x, y in [(90, 36), (60, 96), (100, 98)]: c.e(x - 20, y - 20, x + 20, y + 20, TERRA); c.e(x - 10, y - 10, x + 10, y + 10, (160, 80, 50, 255), w=2)
c.save('RhubarbPots')

c = C()   # the basketing table: where the birds were marked for the race, the rubber rings in a tin, the clock key, a basket
c.r(4, 30, 124, 104, (180, 150, 110, 255), rad=3); c.r(10, 36, 118, 98, (196, 168, 128, 255), w=1)
c.e(18, 44, 46, 72, (170, 176, 182, 255)); c.e(24, 50, 40, 66, (200, 60, 60, 255), w=1)
for k in range(5): c.e(54 + k * 6, 50, 62 + k * 6, 58, (40, 120, 200, 255), w=1)
c.r(54, 64, 112, 92, (200, 170, 110, 255), rad=4)
for x in range(58, 110, 6): c.l([(x, 64), (x, 92)], (160, 130, 80, 255), 1.5)
c.l([(24, 84), (40, 84)], (214, 178, 84, 255), 3)
c.save('BasketingTable')
print('ok')
