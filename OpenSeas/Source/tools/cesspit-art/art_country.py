# The country round the drowned places (round 3 of the perfect cesspit): hedgerows and field gates, haystacks, a scarecrow,
# willows and reeds by the water, a milestone, a hay cart, gorse and a cairn on the headland, a flagstaff.
#   python art_country.py "<...>/Source/staged/files/Textures/OpenSeas/Cesspit/Features"
import math, random
from furniture_base import *
LEAF = (78, 118, 66, 255); LEAFD = (56, 90, 50, 255); LEAFL = (110, 150, 84, 255); HAY = (214, 186, 110, 255); HAYD = (176, 146, 80, 255)
GORSE = (70, 100, 56, 255); YEL = (240, 204, 64, 255); STONE = (150, 146, 136, 255); STONED = (112, 108, 100, 255); WOODG = (150, 140, 120, 255)
random.seed(7)

c = C()   # hedgerow: a thick hawthorn hedge, a few may flowers, a bramble
for k in range(26):
    x = random.uniform(8, 120); y = random.uniform(30, 98); r = random.uniform(14, 22)
    c.e(x - r, y - r, x + r, y + r, random.choice([LEAF, LEAFD, LEAF]), w=0)
for k in range(30):
    x = random.uniform(14, 114); y = random.uniform(30, 96); c.e(x - 4, y - 4, x + 4, y + 4, LEAFL, w=0)
for k in range(9):
    x = random.uniform(16, 112); y = random.uniform(34, 94); c.e(x - 2.5, y - 2.5, x + 2.5, y + 2.5, (246, 240, 236, 255), w=0)
c.save('Hedgerow')

c = C()   # field gate: a five-bar gate, grey with weather, hung on its post, the latch
c.r(4, 30, 14, 112, WOODG, rad=2); c.r(114, 30, 124, 112, WOODG, rad=2)
for y in range(40, 104, 14): c.r(14, y, 114, y + 6, (176, 168, 150, 255), w=1.5)
c.l([(16, 102), (112, 44)], (176, 168, 150, 255), 6); c.l([(20, 46), (20, 100)], (176, 168, 150, 255), 5)
c.r(104, 56, 116, 64, (90, 90, 96, 255), w=1)
c.save('FieldGate')

c = C()   # haystack: a round thatched rick, the thatch held down with rope and stones
c.e(6, 6, 122, 122, HAYD); c.e(14, 14, 114, 114, HAY, w=1.5)
for a in range(0, 360, 20): c.l([(64, 64), (64 + 56 * math.cos(math.radians(a)), 64 + 56 * math.sin(math.radians(a)))], HAYD, 1.5)
c.e(30, 30, 98, 98, (226, 200, 126, 255), w=1); c.e(52, 52, 76, 76, HAYD, w=1)
for a in range(0, 360, 45):
    x = 64 + 54 * math.cos(math.radians(a)); y = 64 + 54 * math.sin(math.radians(a)); c.e(x - 5, y - 5, x + 5, y + 5, STONE, w=1)
c.save('Haystack')

c = C()   # scarecrow: a coat on a cross of sticks, a turnip head in a hat, straw at the cuffs
c.l([(64, 40), (64, 124)], (120, 90, 60, 255), 6); c.l([(18, 58), (110, 58)], (120, 90, 60, 255), 5)
c.p([(40, 52), (88, 52), (94, 100), (34, 100)], (96, 82, 64, 255)); c.l([(64, 54), (64, 98)], OL, 1.5)
c.p([(22, 54), (40, 52), (40, 66), (24, 66)], (96, 82, 64, 255)); c.p([(88, 52), (106, 54), (104, 66), (88, 66)], (96, 82, 64, 255))
for x in (16, 112): c.l([(x, 56), (x + (-6 if x < 64 else 6), 64)], HAY, 2)
c.e(50, 18, 78, 46, (226, 214, 176, 255)); c.r(44, 16, 84, 22, (60, 56, 52, 255)); c.r(52, 4, 76, 18, (60, 56, 52, 255))
c.e(56, 28, 61, 33, OL, w=0); c.e(67, 28, 72, 33, OL, w=0); c.l([(57, 38), (71, 38)], OL, 1.5)
c.save('Scarecrow')

c = C()   # willow: a weeping willow seen from above, its long fronds hanging
c.e(6, 6, 122, 122, (92, 130, 70, 200), w=0)
for a in range(0, 360, 12):
    for rr in (30, 46):
        x = 64 + rr * math.cos(math.radians(a)); y = 64 + rr * math.sin(math.radians(a))
        c.l([(64 + (rr - 18) * math.cos(math.radians(a)), 64 + (rr - 18) * math.sin(math.radians(a))), (x, y)], random.choice([LEAFL, (140, 170, 96, 255)]), 3)
c.e(52, 52, 76, 76, (110, 90, 66, 255), w=1.5)
c.save('WillowTree')

c = C()   # reeds: a clump of reeds and bulrushes
for k in range(18):
    x = random.uniform(24, 104); a = random.uniform(-0.4, 0.4)
    c.l([(x, 120), (x + 60 * math.sin(a), 120 - 90 * math.cos(a))], random.choice([(120, 140, 70, 255), (96, 120, 60, 255), (150, 160, 90, 255)]), 2.5)
for k in range(5):
    x = random.uniform(34, 94); y = random.uniform(24, 50); c.r(x - 3, y, x + 3, y + 16, (110, 70, 40, 255), rad=3)
c.save('Reeds')

c = C()   # milestone: a white-painted stone, black lettering, the miles to a town that isn't there
c.p([(36, 124), (36, 34), (64, 14), (92, 34), (92, 124)], (226, 222, 210, 255))
c.l([(64, 14), (64, 124)], (190, 186, 176, 255), 1)
for y, w in [(42, 14), (52, 8), (72, 12), (82, 6), (98, 10)]: c.l([(64 - w, y), (64 + w, y)], (40, 40, 44, 255), 2.5)
c.save('Milestone')

c = C()   # hay cart: a farm wain heaped with hay, the shafts down on the ground
c.r(20, 10, 108, 106, (150, 110, 70, 255), rad=3)
c.e(14, 6, 114, 100, HAY); c.e(26, 14, 102, 90, (226, 200, 126, 255), w=1)
for y in range(20, 90, 12): c.l([(30, y), (98, y + 4)], HAYD, 1.5)
c.r(8, 24, 20, 56, (80, 62, 44, 255), rad=3); c.r(108, 24, 120, 56, (80, 62, 44, 255), rad=3)
c.r(8, 64, 20, 96, (80, 62, 44, 255), rad=3); c.r(108, 64, 120, 96, (80, 62, 44, 255), rad=3)
c.l([(46, 106), (40, 126)], (150, 110, 70, 255), 4); c.l([(82, 106), (88, 126)], (150, 110, 70, 255), 4)
c.save('HayCart')

c = C()   # gorse: a gorse bush, dark and prickly, in yellow flower even in the dark
for k in range(16):
    x = random.uniform(22, 106); y = random.uniform(26, 104); r = random.uniform(14, 22)
    c.e(x - r, y - r, x + r, y + r, random.choice([GORSE, (58, 84, 48, 255)]), w=0)
for k in range(40):
    x = random.uniform(22, 106); y = random.uniform(24, 104); c.e(x - 3, y - 3, x + 3, y + 3, YEL, w=0)
c.save('GorseBush')

c = C()   # cairn: a heap of grey stones, one more added by everyone who passed
for k, (x, y, r) in enumerate([(40, 96, 22), (86, 96, 22), (64, 100, 20), (50, 72, 18), (78, 72, 18), (64, 50, 16), (64, 30, 12)]):
    c.e(x - r, y - r * 0.8, x + r, y + r * 0.8, random.choice([STONE, STONED, (164, 160, 150, 255)]))
c.save('Cairn')

c = C()   # flagstaff: a white mast with a yard, the halyards, a storm signal flag still flying
c.r(60, 6, 68, 124, (236, 236, 232, 255)); c.l([(36, 30), (92, 30)], (236, 236, 232, 255), 4)
c.l([(36, 30), (64, 116)], (90, 90, 96, 255), 1); c.l([(92, 30), (64, 116)], (90, 90, 96, 255), 1)
c.p([(68, 10), (110, 18), (68, 26)], (200, 40, 40, 255)); c.r(48, 112, 80, 124, STONE)
c.save('Flagstaff')
print('ok')

c = C()   # privy: the earth closet at the bottom of the garden, a heart cut in its door
c.r(24, 10, 104, 122, (120, 130, 100, 255), rad=3); c.p([(18, 14), (64, 2), (110, 14)], (90, 70, 56, 255))
c.r(36, 24, 92, 118, (140, 150, 116, 255), w=1.5)
c.p([(64, 46), (56, 38), (50, 44), (64, 58), (78, 44), (72, 38)], (40, 40, 40, 255), w=0)
c.e(82, 70, 88, 76, (200, 164, 76, 255), w=1)
c.save('Privy')
print('privy ok')
