# The drowned dairy farm (round 9 of the perfect cesspit): the cow stalls of the byre, empty by day and at night each with
# its cow (PitNightShift), the milk float, the milk stand at the lane end, the farmhouse table and dresser, bales of hay,
# an apple tree in the orchard.
#   python art_dairy.py "<...>/Source/staged/files/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *
STRAW = (222, 196, 120, 255); STRAWD = (190, 160, 90, 255); BOARD = (150, 112, 74, 255); CHALK = (240, 240, 230, 255)
COW = (240, 236, 228, 255); PATCH = (60, 50, 46, 255); TIN = (200, 206, 212, 255); GREEN = (80, 130, 70, 255)

def stall(cow):
    c = C()
    c.r(2, 4, 14, 124, BOARD); c.r(114, 4, 126, 124, BOARD)
    c.r(14, 4, 114, 22, (120, 90, 60, 255)); c.r(40, 6, 88, 18, (40, 40, 40, 255), w=1)          # the name board
    c.l([(46, 12), (82, 12)], CHALK, 2)
    c.r(14, 22, 114, 124, STRAW, w=0)
    for x in range(20, 112, 9): c.l([(x, 30), (x + 4, 118)], STRAWD, 1.5)
    c.l([(64, 22), (64, 40)], (110, 110, 116, 255), 2)                                              # the chain
    if cow:
        c.e(30, 30, 98, 116, COW); c.e(40, 44, 66, 70, PATCH, w=0); c.e(70, 80, 92, 104, PATCH, w=0)
        c.e(46, 20, 82, 48, COW); c.e(42, 22, 52, 32, COW, w=1.5); c.e(76, 22, 86, 32, COW, w=1.5)
        c.e(54, 38, 74, 50, (230, 190, 180, 255), w=1.5); c.e(52, 28, 58, 34, OL, w=0); c.e(70, 28, 76, 34, OL, w=0)
    return c
stall(False).save('CowStall'); stall(True).save('CowStallCow')

c = C()   # the milk float: a two-wheeled cart, the churns in it, a brass measure hung on the side, the shafts down
c.l([(44, 2), (50, 40)], (120, 90, 60, 255), 4); c.l([(84, 2), (78, 40)], (120, 90, 60, 255), 4)
c.r(24, 38, 104, 118, (60, 110, 160, 255), rad=6); c.r(30, 44, 98, 112, (210, 190, 150, 255), w=1.5)
for x, y in [(40, 56), (64, 56), (88, 56), (40, 84), (64, 84), (88, 84)]: c.e(x - 10, y - 10, x + 10, y + 10, TIN); c.e(x - 5, y - 5, x + 5, y + 5, (170, 176, 182, 255), w=1)
c.e(4, 60, 24, 116, OL); c.e(104, 60, 124, 116, OL); c.l([(14, 64), (14, 112)], (110, 80, 50, 255), 3); c.l([(114, 64), (114, 112)], (110, 80, 50, 255), 3)
c.e(96, 100, 110, 114, (214, 178, 84, 255), w=1.5)
c.save('MilkFloat')

c = C()   # the milk stand: a wooden platform at the lane end, cart height, the churns on it waiting for the lorry
c.r(6, 30, 122, 108, BOARD); for_y = [46, 76]
for y in for_y: c.l([(6, y), (122, y)], (120, 86, 56, 255), 2)
for x in (32, 64, 96): c.e(x - 14, 46, x + 14, 74, TIN); c.e(x - 7, 53, x + 7, 67, (170, 176, 182, 255), w=1)
c.r(10, 84, 44, 102, CHALK, w=1); c.l([(14, 92), (40, 92)], (90, 90, 96, 255), 1.5)
c.save('MilkStand')

c = C()   # the farmhouse table: long, scrubbed, a great brown teapot, a cottage loaf, a jug of milk, a dish of butter
c.r(4, 26, 124, 102, (214, 196, 160, 255), rad=3); c.r(10, 32, 118, 96, (226, 210, 178, 255), w=1)
c.e(16, 40, 46, 70, (120, 70, 40, 255)); c.e(56, 44, 80, 66, (200, 150, 90, 255)); c.e(60, 34, 76, 48, (210, 160, 100, 255))
c.r(88, 40, 104, 62, (240, 240, 236, 255), w=1.5); c.r(84, 70, 112, 88, (240, 220, 120, 255), rad=4, w=1.5)
c.save('FarmTable')

c = C()   # the dresser: a tall dresser, willow-pattern plates on its rack, jugs on hooks, a drawer half out
c.r(6, 6, 122, 122, (130, 90, 56, 255)); c.r(12, 12, 116, 76, (150, 108, 70, 255), w=1)
for y in (28, 52): c.l([(12, y + 14), (116, y + 14)], (110, 76, 46, 255), 3)
for y in (16, 40):
    for x in range(18, 112, 20): c.e(x, y, x + 18, y + 20, (230, 236, 244, 255), w=1.5); c.e(x + 5, y + 5, x + 13, y + 15, (70, 100, 170, 255), w=0)
c.r(12, 82, 62, 100, (140, 100, 64, 255), w=1.5); c.r(66, 84, 116, 108, (140, 100, 64, 255), w=1.5)
c.e(32, 88, 42, 96, (214, 178, 84, 255), w=1)
c.save('FarmDresser')

c = C()   # bales of hay stacked in the barn, their twine, wisps loose on the floor
for x, y in [(6, 60), (46, 60), (86, 60), (26, 20), (66, 20)]:
    c.r(x, y, x + 38, y + 40, STRAW, rad=2); c.l([(x + 10, y), (x + 10, y + 40)], (170, 140, 80, 255), 2); c.l([(x + 28, y), (x + 28, y + 40)], (170, 140, 80, 255), 2)
for x in range(10, 120, 14): c.l([(x, 108), (x + 6, 120)], STRAWD, 1.5)
c.save('HayBales')

c = C()   # an apple tree in the orchard, old and leaning, apples in it and windfalls in the grass under it
c.e(4, 4, 124, 124, (70, 120, 60, 255)); c.e(16, 16, 112, 112, (90, 140, 70, 255), w=0)
for x, y in [(30, 34), (60, 24), (90, 40), (40, 70), (80, 76), (60, 96), (96, 90), (24, 92)]: c.e(x - 6, y - 6, x + 6, y + 6, (200, 50, 40, 255), w=1.5)
c.e(56, 56, 72, 72, (110, 80, 50, 255), w=1.5)
c.save('AppleTree')
print('ok')
