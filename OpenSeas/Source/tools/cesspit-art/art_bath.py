# The drowned bathhouse (round 14): bath lockers, a slipper bath, a massage slab, a towel stack, a cane rest couch, and
# a steam vent (by day) that is a cold vent (by night).
#   python art_bath.py "<...>/Source/staged/files/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *
WOOD = (150, 110, 70, 255); WOODD = (110, 78, 48, 255); BRASS = (210, 176, 90, 255); GREEN = (90, 150, 120, 255)
WHITE = (236, 236, 226, 255); ENAMEL = (226, 232, 228, 255); MARBLE = (220, 216, 206, 255); CANE = (200, 168, 110, 255)

c = C()   # bath lockers: a rank of wooden lockers, brass numbers, a key on a rubber wristband in one
c.r(6, 24, 122, 108, WOODD)
for i, x in enumerate(range(8, 120, 28)):
    c.r(x, 28, x + 26, 104, WOOD, w=2); c.e(x + 9, 36, x + 17, 44, BRASS, w=1); c.l([(x + 4, 52), (x + 22, 52)], WOODD, 1.5)
c.e(72, 66, 86, 82, (190, 70, 60, 255), w=2)
c.save('BathLockers')

c = C()   # a slipper bath: a deep enamel bath, high at one end like a slipper, the taps on the wall outside it
c.r(14, 20, 114, 110, (200, 210, 204, 255), w=2)
c.p([(28, 34), (100, 30), (106, 50), (106, 104), (28, 100)], ENAMEL)
c.p([(36, 44), (96, 42), (98, 96), (36, 94)], (150, 186, 180, 255), w=2)
c.e(40, 86, 48, 94, (90, 90, 90, 255), w=1)
c.r(54, 8, 74, 18, BRASS, w=2); c.e(48, 6, 58, 16, BRASS, w=1); c.e(70, 6, 80, 16, BRASS, w=1)
c.save('SlipperBath')

c = C()   # a massage slab: a marble slab on a plinth in the hot room, a wooden headrest, a bucket and a brush
c.r(18, 10, 110, 118, (180, 176, 166, 255), rad=4); c.r(24, 16, 104, 112, MARBLE, rad=3)
c.l([(30, 40), (60, 70), (50, 100)], (190, 186, 178, 255), 1.5)
c.r(44, 18, 84, 30, WOOD, rad=4)
c.save('MassageSlab')

c = C()   # a towel stack: slatted shelves of folded towels, white with a green stripe
c.r(10, 10, 118, 118, WOODD)
for y in (16, 50, 84):
    c.r(14, y + 26, 114, y + 30, WOOD, w=1)
    for x in (16, 48, 80):
        c.r(x, y, x + 30, y + 26, WHITE, w=2); c.l([(x + 2, y + 18), (x + 28, y + 18)], GREEN, 3)
c.save('TowelStack')

c = C()   # a cane rest couch in the cooling room, a folded sheet on it
c.r(14, 26, 114, 104, CANE, rad=8); c.r(14, 26, 34, 104, (176, 144, 90, 255), rad=8)
for x in range(40, 112, 8): c.l([(x, 30), (x, 100)], (170, 138, 88, 255), 1.5)
c.r(64, 40, 100, 90, WHITE, w=2)
c.save('RestCouch')

def vent(hot):
    c = C()
    c.e(18, 18, 110, 110, (120, 124, 120, 255)); c.e(26, 26, 102, 102, (60, 66, 64, 255), w=2)
    for x in range(34, 98, 10): c.l([(x, 30), (x, 98)], (140, 144, 140, 255), 3)
    if hot:
        for x0 in (44, 64, 84):
            c.l([(x0, 96), (x0 - 8, 78), (x0 + 4, 60), (x0 - 6, 42), (x0 + 2, 24), (x0 - 4, 8)], (246, 246, 242, 255), 5)
    else:
        for (x, y) in [(30, 64), (98, 60), (64, 28), (62, 100)]: c.e(x - 6, y - 6, x + 6, y + 6, (210, 228, 240, 255), w=1)
        c.l([(20, 64), (6, 64)], (200, 200, 200, 255), 2); c.l([(108, 64), (122, 64)], (200, 200, 200, 255), 2)
    return c
vent(True).save('SteamVent'); vent(False).save('ColdVent')
print('ok')
