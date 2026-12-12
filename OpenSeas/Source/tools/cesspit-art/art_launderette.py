# The drowned launderette (round 10 of the perfect cesspit): the tumble dryers along the back wall (and at night, going
# round by themselves, lit), the biggest dryer, the soap-powder machine and the change machine, the notice board of cards,
# the service-wash bags, the boiler, the shops on the parade with their roller shutters down, and the street: a Belisha
# beacon, a telephone box (lit at night), a bus shelter.
#   python art_launderette.py "<...>/Source/staged/files/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *
STEELW = (226, 228, 226, 255); CHROME = (190, 196, 200, 255); ORANGE = (230, 130, 40, 255); TEAL = (40, 150, 150, 255)
GLASSD = (60, 80, 90, 255); RED = (190, 36, 40, 255); AMBER = (250, 170, 40, 255)

def dryer(lit, big=False):
    c = C()
    c.r(4, 4, 124, 124, STEELW, rad=4); c.r(10, 10, 118, 28, CHROME, w=1.5)
    for x in (20, 36): c.e(x - 4, 15, x + 4, 23, ORANGE if lit else (150, 150, 150, 255), w=1)
    c.r(84, 14, 110, 24, (40, 40, 44, 255), w=1)
    c.e(20, 36, 108, 120, CHROME); c.e(28, 44, 100, 112, (255, 220, 160, 255) if lit else GLASSD, w=2)
    if lit:
        for a, col in [((36, 60), (210, 80, 80, 255)), ((70, 88), (80, 120, 200, 255)), ((52, 84), (240, 240, 240, 255)), ((76, 56), (230, 200, 60, 255))]:
            c.e(a[0] - 10, a[1] - 8, a[0] + 10, a[1] + 8, col, w=1)
    else:
        c.e(40, 58, 70, 80, (90, 110, 120, 255), ol=None, w=0)
    return c
dryer(False).save('TumbleDryer'); dryer(True).save('TumbleDryerOn')

c = C()   # the biggest dryer: an industrial drum twice the size of the rest, its door ajar, something big and warm inside
c.r(2, 2, 126, 126, (210, 212, 210, 255), rad=6); c.r(8, 8, 120, 24, CHROME, w=1.5)
c.e(12, 28, 116, 124, CHROME); c.e(20, 36, 108, 116, (60, 50, 44, 255), w=2)
c.e(30, 50, 98, 104, (120, 86, 56, 255), w=0); c.e(40, 58, 60, 74, (140, 104, 70, 255), w=0)
c.p([(96, 40), (124, 54), (122, 100), (98, 112)], (190, 210, 220, 160), w=2)
c.save('BigDryer')

c = C()   # the soap-powder machine: a red vending machine, the little boxes behind glass, the coin slot, a box in the tray
c.r(14, 4, 114, 124, RED, rad=4); c.r(22, 12, 106, 76, (220, 230, 236, 255), w=1.5)
for x in range(28, 100, 18):
    for y in (18, 46): c.r(x, y, x + 14, y + 24, (60, 120, 200, 255), w=1); c.l([(x + 2, y + 10), (x + 12, y + 10)], (250, 250, 250, 255), 2)
c.r(30, 84, 98, 98, (200, 200, 206, 255), w=1.5); c.r(40, 104, 90, 118, (40, 40, 44, 255), w=1.5); c.r(56, 106, 72, 116, (60, 120, 200, 255), w=1)
c.save('SoapDispenser')

c = C()   # the change machine: a steel box on the wall, a slot for a note, a cup full of shillings
c.r(24, 8, 104, 120, CHROME, rad=4); c.r(32, 18, 96, 40, (40, 44, 48, 255), w=1.5); c.l([(40, 29), (88, 29)], (120, 200, 120, 255), 2)
c.r(44, 50, 84, 58, (30, 30, 30, 255), w=1); c.e(44, 80, 84, 112, (150, 156, 160, 255))
for x, y in [(54, 92), (64, 88), (72, 96), (60, 100)]: c.e(x - 5, y - 5, x + 5, y + 5, (210, 210, 200, 255), w=1)
c.save('ChangeMachine')

c = C()   # the notice board: cork, cards pinned on it — ironing done, cat lost, room to let, a lost sock (one)
c.r(4, 10, 124, 118, (150, 110, 70, 255), rad=2); c.r(10, 16, 118, 112, (190, 150, 100, 255), w=1)
for (x, y, w, h, col) in [(16, 22, 34, 22, (250, 250, 240, 255)), (56, 20, 30, 28, (250, 240, 160, 255)), (92, 24, 22, 30, (230, 240, 250, 255)),
                          (20, 54, 30, 26, (250, 220, 220, 255)), (58, 58, 40, 20, (250, 250, 240, 255)), (24, 86, 26, 20, (220, 250, 220, 255)), (64, 84, 44, 22, (250, 250, 240, 255))]:
    c.r(x, y, x + w, y + h, col, w=1); c.e(x + w / 2 - 2, y - 2, x + w / 2 + 2, y + 2, RED, w=0)
    c.l([(x + 4, y + h / 2), (x + w - 4, y + h / 2)], (90, 90, 110, 255), 1)
c.save('NoticeBoard')

c = C()   # the service wash: laundry bags on the counter, each with its ticket, washed and folded and never collected
c.r(4, 50, 124, 120, (200, 190, 170, 255), rad=3)
for x, col in [(10, (230, 230, 240, 255)), (44, (220, 236, 220, 255)), (78, (240, 226, 210, 255))]:
    c.p([(x, 76), (x + 36, 76), (x + 32, 22), (x + 22, 10), (x + 10, 12), (x + 4, 22)], col)
    c.r(x + 12, 50, x + 26, 62, (250, 240, 160, 255), w=1)
c.save('ServiceWashBags')

c = C()   # the boiler: a great copper-and-iron boiler, gauges, a pipe going off, the pilot light blue in its window
c.e(10, 10, 118, 118, (170, 100, 60, 255)); c.e(20, 20, 108, 108, (190, 120, 76, 255), w=1)
c.e(48, 30, 80, 62, (240, 240, 230, 255)); c.l([(64, 46), (74, 38)], OL, 2)
c.r(46, 76, 82, 100, (40, 40, 44, 255), w=2); c.e(56, 82, 72, 96, (80, 140, 250, 255), w=0)
c.l([(110, 64), (128, 64)], (90, 90, 96, 255), 8)
c.save('Boiler')

c = C()   # a roller shutter down over a shop on the parade, a padlock, a bill half torn off, chalked hopscotch at its foot
c.r(2, 2, 126, 126, (150, 156, 160, 255))
for y in range(8, 120, 8): c.l([(2, y), (126, y)], (120, 126, 130, 255), 2)
c.r(56, 108, 72, 124, (200, 170, 60, 255), w=1.5)
c.r(14, 30, 48, 70, (240, 236, 200, 255), w=1); c.l([(18, 40), (44, 40)], RED, 2); c.l([(18, 52), (40, 52)], (60, 60, 70, 255), 1.5)
c.save('RollerShutter')

c = C()   # a Belisha beacon: an amber globe on a black-and-white pole at the zebra crossing, blinking
c.e(28, 28, 100, 100, AMBER); c.e(42, 42, 86, 86, (255, 220, 120, 255), w=0)
c.e(54, 54, 74, 74, None, ol=(40, 40, 40, 255), w=3)
c.save('BelishaBeacon')

def phonebox(lit):
    c = C()
    c.r(14, 6, 114, 122, RED, rad=6); c.r(20, 12, 108, 30, (230, 230, 220, 255) if lit else (200, 200, 190, 255), w=1.5)
    c.l([(36, 21), (92, 21)], (40, 40, 40, 255), 2)
    for x in range(26, 104, 14):
        for y in range(38, 112, 14): c.r(x, y, x + 10, y + 10, (255, 236, 170, 255) if lit else (120, 150, 160, 255), w=1)
    return c
phonebox(False).save('PhoneBox'); phonebox(True).save('PhoneBoxLit')

c = C()   # a bus shelter: a glass shelter with a bench in it, the timetable in its frame, a ticket on the floor
c.r(2, 30, 126, 98, (90, 110, 120, 255), rad=2); c.r(8, 36, 120, 92, (190, 214, 220, 180), w=1)
c.r(12, 76, 116, 88, (150, 110, 70, 255), w=1.5); c.r(14, 40, 40, 66, (240, 240, 230, 255), w=1)
for y in (46, 52, 58): c.l([(18, y), (36, y)], (60, 60, 80, 255), 1)
c.r(80, 56, 90, 62, (230, 220, 150, 255), w=1)
c.save('BusShelter')
print('ok')
