# Batch 1 furniture: the kitchen, the boatyard, the ice-cream parlour.
#   python art_batch1.py "<...>/Source/staged/files/Textures/OpenSeas/Cesspit/Features"
import math, random
from furniture_base import *
COPPER = (196, 112, 62, 255); COPPERD = (150, 80, 44, 255); COPPERL = (226, 150, 96, 255); IRON = (60, 62, 68, 255)
GLASS = (190, 220, 230, 255); MARBLE = (232, 230, 224, 255); MARBLED = (196, 194, 188, 255); BRASSG = (110, 160, 120, 255)
TAR = (30, 28, 26, 255); ROPE = (196, 160, 100, 255); ROPED = (150, 118, 70, 255); OAK = (168, 120, 74, 255)
JARS = [(196, 80, 60, 255), (220, 170, 70, 255), (120, 150, 80, 255), (170, 100, 150, 255), (230, 220, 190, 255)]
ICE = [(250, 190, 210, 255), (200, 240, 210, 255), (250, 240, 170, 255), (190, 210, 250, 255), (230, 200, 250, 255), (250, 210, 170, 255)]

# ---- the kitchen
# a great copper stockpot, seen from above at an angle: a rim, a dark broth, a ladle, two handles (3x3)
c = C()
c.e(8, 30, 120, 122, COPPERD); c.e(12, 22, 116, 110, COPPER); c.e(20, 28, 108, 98, (90, 60, 40, 255), w=3)
c.e(26, 34, 102, 92, (150, 110, 60, 255), w=0)
for x, y in ((46, 50), (70, 60), (58, 76), (84, 48)): c.e(x, y, x + 8, y + 6, (180, 140, 80, 255), w=0)
c.r(0, 56, 14, 70, COPPERD, rad=3); c.r(114, 56, 128, 70, COPPERD, rad=3)
c.l([(66, 64), (100, 10)], STEEL, 4); c.e(58, 58, 76, 72, STEELD, w=2)
c.l([(40, 20), (36, 8)], (230, 230, 230, 160), 3); c.l([(64, 18), (68, 4)], (230, 230, 230, 160), 3); c.l([(88, 20), (86, 8)], (230, 230, 230, 160), 3)
c.save('StockPot')
# pantry shelves: three shelves of jars and crocks
c = C()
c.r(12, 8, 116, 122, WOODD, rad=2); c.r(18, 14, 110, 118, (70, 50, 34, 255), w=1)
rng = random.Random(5)
for k, y in enumerate((44, 78, 112)):
    c.r(16, y, 112, y + 5, WOOD, w=1.5)
    x = 21
    while x < 104:
        w = rng.choice((10, 12, 14)); h = rng.choice((18, 22, 26)); col = rng.choice(JARS)
        c.r(x, y - h, x + w, y, col, rad=2, w=1.5); c.r(x + 1, y - h - 4, x + w - 1, y - h, (200, 200, 190, 255), w=1)
        x += w + 3
c.save('PantryShelf')
# scullery sink: a deep stone sink on brick piers, a brass tap, a scrubbing brush
c = C()
c.r(14, 84, 30, 122, (150, 80, 66, 255)); c.r(98, 84, 114, 122, (150, 80, 66, 255))
c.r(6, 34, 122, 90, (200, 198, 186, 255), rad=4); c.r(18, 44, 110, 82, (120, 128, 130, 255), rad=3)
c.r(24, 50, 104, 76, (80, 110, 120, 255), rad=2, w=0)
c.l([(64, 34), (64, 14), (76, 14), (76, 24)], (180, 150, 70, 255), 5); c.e(58, 6, 70, 18, (180, 150, 70, 255))
c.r(86, 38, 112, 46, WOOD, rad=2, w=1.5)
for x in range(88, 111, 4): c.l([(x, 46), (x, 52)], (220, 200, 150, 255), 1.5)
c.save('Sink')
# the cooks' table: a long scrubbed deal table, a board, a cleaver, onions
c = C()
c.r(16, 80, 24, 122, WOODD); c.r(104, 80, 112, 122, WOODD)
c.r(4, 40, 124, 86, (214, 190, 150, 255), rad=2); c.l([(6, 56), (122, 56)], (190, 166, 128, 255), 1.5); c.l([(6, 70), (122, 70)], (190, 166, 128, 255), 1.5)
c.r(20, 46, 62, 76, (176, 128, 80, 255), rad=3)
c.p([(30, 52), (54, 52), (54, 64), (30, 66)], STEEL); c.r(54, 55, 62, 61, (40, 30, 24, 255), w=1)
for x, y in ((76, 50), (90, 58), (100, 48)): c.e(x, y, x + 12, y + 12, (200, 150, 90, 255), w=2)
c.save('PrepTable')
# plate rack: a wooden rack of white plates on edge, two rows
c = C()
c.r(8, 14, 120, 118, WOOD, rad=2); c.r(14, 20, 114, 112, (90, 62, 40, 255), w=1)
for y0 in (24, 70):
    c.r(14, y0 + 38, 114, y0 + 42, WOODD, w=1)
    for x in range(18, 110, 9): c.e(x, y0, x + 8, y0 + 38, MILK, w=1.5); c.e(x + 2, y0 + 8, x + 6, y0 + 30, (214, 222, 232, 255), w=0)
c.save('PlateRack')

# ---- the boatyard
# a boat's frame: one pair of sawn oak ribs standing up from the keel, top-down: a U opening up
c = C()
c.r(56, 4, 72, 124, OAK, w=2)                      # the keel, running through
c.l([(64, 64), (30, 56), (14, 38), (10, 16)], OL, 13); c.l([(64, 64), (30, 56), (14, 38), (10, 16)], OAK, 8)
c.l([(64, 64), (98, 56), (114, 38), (118, 16)], OL, 13); c.l([(64, 64), (98, 56), (114, 38), (118, 16)], OAK, 8)
c.l([(10, 18), (118, 18)], (120, 90, 60, 255), 3)   # a cross spall holding the frame to shape
for x, y in ((30, 56), (98, 56), (64, 64)): c.e(x - 3, y - 3, x + 3, y + 3, (60, 60, 60, 255), w=0)
c.save('BoatFrame')
# the name board: a long board on the shed wall, boats' names painted in white
c = C()
c.r(4, 30, 124, 98, (40, 70, 90, 255), rad=3); c.r(10, 36, 118, 92, (50, 86, 108, 255), w=1.5)
rng = random.Random(9)
for y in (42, 54, 66, 78):
    x = 16
    while x < 110:
        w = rng.choice((10, 14, 18, 22));
        if x + w > 112: break
        c.r(x, y, x + w, y + 6, (230, 226, 210, 255), w=0); x += w + 6
for x in (20, 108): c.e(x - 3, 22, x + 3, 30, (160, 150, 120, 255), w=1.5); c.l([(x, 30), (x, 36)], (160, 150, 120, 255), 1.5)
c.save('NameBoard')
# tar pot: a black iron pot of pitch on a little brazier, a brush stuck in it
c = C()
c.l([(34, 120), (46, 84)], IRON, 5); c.l([(94, 120), (82, 84)], IRON, 5); c.l([(64, 122), (64, 90)], IRON, 5)
c.e(40, 92, 88, 106, (220, 120, 50, 255), w=2)
c.p([(26, 46), (102, 46), (94, 92), (34, 92)], IRON); c.e(24, 36, 104, 56, (60, 60, 64, 255)); c.e(32, 40, 96, 52, TAR, w=0)
c.l([(72, 46), (100, 8)], WOOD, 6); c.e(64, 40, 80, 52, TAR, w=0)
c.save('TarPot')
# ropes and blocks: a rack on the wall, coils of rope hung on pegs, wooden blocks on hooks
c = C()
c.r(4, 10, 124, 22, WOODD, rad=2)
for x in (26, 64, 102):
    c.e(x - 18, 24, x + 18, 70, ROPE); c.e(x - 10, 32, x + 10, 62, ROPED, w=2); c.e(x - 5, 40, x + 5, 54, (0, 0, 0, 0), w=2)
    c.l([(x, 16), (x, 28)], (90, 90, 90, 255), 3)
for x in (44, 84):
    c.l([(x, 16), (x, 84)], ROPED, 3); c.r(x - 9, 84, x + 9, 108, OAK, rad=6); c.e(x - 5, 90, x + 5, 100, (90, 70, 50, 255), w=1.5)
    c.l([(x, 108), (x, 124)], ROPED, 3)
c.save('BlockRack')
# a stack of planks, seasoning, with sticks between the layers
c = C()
for k in range(5):
    y = 100 - k * 18
    c.r(8, y, 120, y + 14, OAK if k % 2 == 0 else (186, 140, 92, 255), rad=1)
    for x in (24, 64, 104): c.r(x - 3, y - 4, x + 3, y, WOODD, w=1)
    c.l([(10, y + 7), (118, y + 7)], (140, 100, 64, 255), 1)
c.save('TimberStack')
# saw horses with a plank across, a saw lying on it
c = C()
for x in (22, 106):
    c.l([(x - 12, 122), (x, 70)], WOODD, 6); c.l([(x + 12, 122), (x, 70)], WOODD, 6)
c.r(4, 60, 124, 76, OAK, rad=1); c.l([(6, 68), (122, 68)], (140, 100, 64, 255), 1)
c.p([(34, 40), (96, 50), (96, 58), (34, 54)], STEEL); c.r(96, 44, 112, 62, WOOD, rad=4)
for x in range(38, 94, 5): c.l([(x, 54 + (x - 34) * 0.06), (x + 2, 58 + (x - 34) * 0.06)], STEELD, 1.5)
c.save('SawHorse')

# ---- the ice-cream parlour
# a round marble table on a twisted iron foot, a glass dish and a long spoon on it
c = C()
c.l([(64, 90), (64, 118)], IRON, 6); c.e(40, 112, 88, 124, IRON)
c.e(14, 26, 114, 96, MARBLE); c.e(22, 34, 106, 88, MARBLED, w=1)
for k in range(3): c.l([(30 + k * 20, 50), (44 + k * 22, 74)], (210, 206, 200, 255), 1)
c.p([(52, 40), (76, 40), (70, 56), (58, 56)], GLASS, w=2); c.e(54, 30, 74, 46, ICE[0], w=2); c.l([(64, 56), (64, 66)], GLASS, 3)
c.l([(78, 64), (96, 42)], STEEL, 3)
c.save('MarbleTable')
# a little wire chair: a heart-shaped wire back, a round seat, thin legs
c = C()
for x0, x1 in ((40, 34), (88, 94), (50, 48), (78, 80)): c.l([(x0, 84), (x1, 124)], IRON, 3)
c.e(30, 70, 98, 92, (200, 70, 80, 255)); c.e(36, 74, 92, 88, (220, 90, 100, 255), w=0)
c.l([(40, 78), (36, 40), (46, 20), (60, 24), (64, 34), (68, 24), (82, 20), (92, 40), (88, 78)], IRON, 3)
c.l([(48, 70), (46, 42), (56, 32), (64, 44), (72, 32), (82, 42), (80, 70)], IRON, 2)
c.save('WireChair')
# the soda fountain: a marble block, a row of brass taps gone green, syrup jars on top
c = C()
c.r(8, 56, 120, 122, MARBLE, rad=3); c.r(16, 64, 112, 114, MARBLED, w=1.5)
c.r(8, 46, 120, 58, (150, 120, 90, 255), rad=2)
for i, x in enumerate(range(20, 112, 18)):
    c.l([(x, 46), (x, 30), (x + 8, 30), (x + 8, 38)], BRASSG, 5); c.e(x - 4, 22, x + 4, 32, BRASSG)
for i, x in enumerate((18, 46, 74, 102)):
    c.r(x, 2, x + 14, 22, ICE[i], rad=3, w=2); c.r(x + 2, 0, x + 12, 4, STEEL, w=1)
c.e(54, 80, 74, 100, (90, 150, 110, 255), w=2)
c.save('SodaFountain')
# a booth: a high-backed bench seat in red leather, buttoned
c = C()
c.r(6, 8, 122, 60, (150, 40, 50, 255), rad=6); c.r(14, 16, 114, 52, (176, 56, 64, 255), rad=4, w=1.5)
for x in range(26, 110, 16):
    for y in (26, 42): c.e(x - 2, y - 2, x + 2, y + 2, (110, 30, 36, 255), w=0)
c.r(6, 60, 122, 100, (186, 64, 72, 255), rad=4); c.r(6, 100, 122, 122, WOODD, rad=2)
c.l([(64, 62), (64, 98)], (140, 40, 50, 255), 2)
c.save('Booth')
# the freezer chest: a lidded cabinet, the lid up, tubs of ice cream in rows in the frost
c = C()
c.r(6, 50, 122, 122, (226, 232, 236, 255), rad=4); c.r(14, 58, 114, 112, (200, 214, 222, 255), w=1.5)
c.p([(6, 50), (122, 50), (112, 12), (16, 12)], (236, 240, 244, 255)); c.p([(22, 18), (106, 18), (114, 46), (14, 46)], (170, 200, 214, 255), w=1.5)
for row, y in enumerate((22, 34)):
    for i, x in enumerate(range(22 - row * 4, 104, 16)):
        c.e(x, y, x + 14, y + 10, ICE[(i + row * 2) % len(ICE)], w=1.5)
c.r(54, 82, 74, 90, STEEL, rad=2, w=1.5)
c.save('IceTubs')
print('drawn')

# ---- added after the first look
# a capstan at the head of a slip: an iron drum on a post, bars stuck out of its head, a turn of cable round it
c = C()
c.e(30, 92, 98, 120, (70, 70, 76, 255))
c.r(38, 46, 90, 104, IRON, rad=6); c.e(38, 92, 90, 112, IRON)
for y in (60, 70, 80): c.l([(38, y), (90, y + 4)], ROPED, 5)
c.e(30, 30, 98, 56, (90, 92, 98, 255)); c.e(40, 34, 88, 50, IRON, w=2)
for ang in range(0, 360, 60):
    a = math.radians(ang); c.l([(64, 43), (64 + math.cos(a) * 60, 43 + math.sin(a) * 22)], OAK, 6)
c.save('Capstan')
# a boat laid up on the hard on blocks and shores, top-down, long and narrow (drawn to be stretched to 3x5)
c = C()
for y in (24, 64, 104): c.r(30, y, 98, y + 8, WOODD, w=1.5)            # the blocks under her
c.p([(64, 2), (100, 30), (108, 70), (100, 112), (84, 126), (44, 126), (28, 112), (20, 70), (28, 30)], (60, 84, 110, 255))
c.p([(64, 10), (92, 34), (98, 70), (92, 108), (80, 118), (48, 118), (36, 108), (30, 70), (36, 34)], (170, 132, 88, 255), w=2)
for y in (40, 60, 80, 100): c.l([(34, y), (94, y)], (130, 96, 60, 255), 3)    # her thwarts
c.l([(64, 10), (64, 118)], (130, 96, 60, 255), 2)
for x, y in ((14, 50), (114, 50), (14, 92), (114, 92)): c.l([(x, y), (64 + (x - 64) * 0.62, y)], OAK, 4)   # the shores
c.save('LaidUpBoat')
print('more drawn')
# a joiner's bench: a heavy bench with a vice at one end, planes and a mallet on it, shavings underneath
c = C()
c.l([(16, 84), (16, 122)], WOODD, 7); c.l([(112, 84), (112, 122)], WOODD, 7); c.l([(16, 108), (112, 108)], WOODD, 5)
c.r(4, 58, 124, 86, OAK, rad=2); c.l([(6, 72), (122, 72)], (140, 100, 64, 255), 1.5)
c.r(4, 50, 22, 92, WOODD, rad=2); c.l([(13, 50), (13, 36)], IRON, 4); c.e(6, 30, 20, 40, IRON)
c.r(40, 46, 70, 58, WOOD, rad=3); c.r(50, 40, 60, 48, WOODD, w=1.5)
c.r(82, 50, 112, 58, (200, 160, 110, 255), rad=2); c.l([(96, 50), (104, 34)], WOODD, 4)
for x, y in ((30, 118), (60, 120), (92, 116)): c.e(x, y, x + 14, y + 6, (230, 200, 150, 255), w=1)
c.save('JoinersBench')
# spars on trestles: long masts and yards laid across three trestles, seasoning
c = C()
for x in (14, 64, 114):
    c.l([(x - 10, 124), (x, 92)], WOODD, 5); c.l([(x + 10, 124), (x, 92)], WOODD, 5)
for k, y in enumerate((40, 56, 72, 88)):
    c.r(2, y, 126, y + 10, (196, 150, 96, 255) if k % 2 else (176, 132, 82, 255), rad=5, w=2)
c.save('SparRack')
