# The drowned grand hotel (round 5 of the perfect cesspit): the locked numbered doors of the corridors, one with a
# do-not-disturb card, the breakfast tray left outside, the revolving door, a restaurant table, the bar, the palm
# court's grand piano.
#   python art_hotel.py "<...>/Source/staged/files/Textures/OpenSeas/Cesspit/Features"
import math
from furniture_base import *
MAHOG = (110, 50, 34, 255); MAHOGL = (140, 70, 46, 255); BRASS = (214, 178, 84, 255); CLOTH = (240, 238, 232, 255)
SILVER = (200, 204, 212, 255); GLASS = (190, 214, 226, 200); RED = (150, 34, 44, 255); BLACK = (30, 28, 30, 255)

def door(dnd):
    c = C()
    c.r(14, 2, 114, 126, MAHOG, rad=2); c.r(22, 10, 106, 60, MAHOGL, w=1.5); c.r(22, 68, 106, 118, MAHOGL, w=1.5)
    c.r(50, 20, 78, 34, BRASS, rad=2); c.l([(56, 27), (72, 27)], (90, 70, 30, 255), 2)        # the number
    c.e(88, 62, 98, 72, BRASS); c.r(91, 74, 95, 82, BLACK, w=0)                               # the handle, the keyhole
    if dnd:
        c.l([(93, 62), (84, 84)], (60, 60, 60, 255), 1); c.l([(93, 62), (102, 84)], (60, 60, 60, 255), 1)
        c.r(78, 84, 108, 104, CLOTH, w=1); c.l([(82, 90), (104, 90)], RED, 2); c.l([(82, 96), (100, 96)], RED, 2)
    return c
door(False).save('LockedDoor'); door(True).save('LockedDoorDND')

c = C()   # breakfast tray: on the carpet outside a door, a silver dome, a pot of tea, a folded paper, untouched
c.r(14, 26, 114, 102, SILVER, rad=6); c.r(20, 32, 108, 96, (226, 228, 232, 255), w=1)
c.e(28, 40, 72, 84, (214, 218, 226, 255)); c.e(44, 54, 56, 66, SILVER, w=1)                # the dome
c.e(78, 40, 100, 62, CLOTH, w=1.5); c.l([(98, 50), (106, 46)], CLOTH, 3)                    # the pot
c.r(78, 68, 104, 90, (236, 230, 214, 255), w=1); c.l([(82, 74), (100, 74)], (90, 90, 96, 255), 1); c.l([(82, 80), (96, 80)], (90, 90, 96, 255), 1)
c.save('BreakfastTray')

c = C()   # revolving door: four glazed wings on a brass post in a round drum, turning by itself
c.e(4, 4, 124, 124, BRASS); c.e(12, 12, 116, 116, (120, 84, 60, 255), w=1.5)
for a in (20, 110, 200, 290):
    x, y = 64 + 52 * math.cos(math.radians(a)), 64 + 52 * math.sin(math.radians(a))
    c.l([(64, 64), (x, y)], MAHOG, 7); c.l([(64, 64), (x, y)], GLASS, 3)
c.e(56, 56, 72, 72, BRASS)
c.save('RevolvingDoor')

c = C()   # restaurant table: a round table under a white cloth, laid for two, a rose in a vase, two chairs pulled out
for ang in (90, 270):
    x, y = 64 + 48 * math.cos(math.radians(ang)), 64 + 48 * math.sin(math.radians(ang))
    c.r(x - 14, y - 12, x + 14, y + 12, (150, 110, 70, 255), rad=4); c.r(x - 10, y - 8, x + 10, y + 8, RED, rad=3, w=1)
c.e(22, 22, 106, 106, CLOTH); c.e(30, 30, 98, 98, (232, 230, 224, 255), w=1)
c.e(48, 34, 80, 54, SILVER, w=1.5); c.e(48, 74, 80, 94, SILVER, w=1.5)
c.e(58, 56, 70, 68, (200, 220, 236, 255), w=1); c.e(60, 52, 68, 60, RED, w=1)
c.save('DiningTable')

c = C()   # bar counter: a mahogany bar with a brass foot rail, the beer pulls, glasses, a bottle left open
c.r(2, 40, 126, 94, MAHOG, rad=3); c.r(2, 40, 126, 56, MAHOGL, w=1.5); c.l([(2, 100), (126, 100)], BRASS, 3)
for x in (20, 34, 48): c.r(x - 3, 22, x + 3, 50, (236, 230, 214, 255), rad=2); c.e(x - 4, 18, x + 4, 26, BLACK, w=0)
for x in range(70, 120, 12): c.e(x - 5, 60, x + 5, 70, GLASS, w=1)
c.r(96, 20, 104, 50, (60, 110, 70, 255), rad=2)
c.save('BarCounter')

c = C()   # grand piano: a black grand, its lid up on the stick, the music open, the stool out
c.p([(14, 20), (90, 20), (118, 50), (118, 90), (96, 112), (14, 112)], BLACK)
c.p([(22, 28), (88, 28), (110, 52), (110, 86), (92, 104), (22, 104)], (54, 50, 54, 255), w=1)
c.r(14, 20, 24, 112, (236, 236, 230, 255), w=1)
for y in range(24, 110, 7): c.l([(14, y), (24, y)], OL, 1)
c.l([(24, 30), (100, 104)], (90, 90, 96, 255), 2)
c.r(0, 54, 10, 78, (90, 60, 40, 255), rad=2)
c.save('GrandPiano')
print('ok')
