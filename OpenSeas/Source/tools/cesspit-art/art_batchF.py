# Batch F furniture: the sponge cathedral, the salt cathedral, the bone choir, the drowned garden, the glass garden.
#   python art_batchF.py "<...>/Source/staged/files/Textures/OpenSeas/Cesspit/Features"
import math, random
from furniture_base import *
BONE = (236, 228, 204, 255); BONED = (196, 186, 158, 255); BONEL = (250, 246, 232, 255); MARROW = (150, 120, 96, 255)
SALT = (246, 226, 226, 255); ROSE = (232, 176, 180, 255); ROSED = (196, 136, 144, 255); SALTW = (252, 246, 244, 255)
STONE = (176, 172, 160, 255); STONED = (132, 128, 118, 255); MOSS = (88, 120, 76, 255); MOSSD = (60, 90, 56, 255)
WEED = (96, 128, 70, 255); GLASS = (190, 228, 232, 150); GLASSE = (120, 170, 180, 255); GLOW = (255, 236, 150, 255)
SPONGE = (214, 230, 226, 170); SPONGEE = (140, 170, 168, 255)

# ---- the sponge cathedral
c = C()   # a toppled glass sponge: a lattice vase lying on its side, cracked, its silica threads spilling
c.p([(10, 70), (90, 46), (110, 60), (114, 80), (96, 96), (16, 92)], SPONGE, SPONGEE, 2.5)
for i in range(1, 9):
    t = i / 9.0
    x0, y0 = 10 + 80 * t, 70 - 24 * t; x1, y1 = 16 + 80 * t, 92 + 4 * t
    c.l([(x0, y0), (x1, y1)], SPONGEE, 1.2)
for k in range(4):
    c.l([(14 + k * 20, 74 - k * 6), (40 + k * 20, 88 - k * 2)], SPONGEE, 1)
c.e(92, 50, 116, 96, (170, 200, 200, 200), SPONGEE, 2)
c.e(98, 58, 110, 88, (70, 90, 96, 200), SPONGEE, 1.5)
for k in range(7):
    x = 30 + k * 11; c.l([(x, 96), (x - 6 + k % 3 * 4, 112)], (220, 236, 236, 255), 1)
c.save('FallenSponge')

# ---- the salt cathedral
c = C()   # an altar cut out of the rock salt: a long block, rose veins in it, worn steps, a salt-crusted cloth
c.r(4, 40, 124, 112, SALT, ROSED, 3, rad=3)
c.r(4, 98, 124, 120, (236, 206, 206, 255), ROSED, 2.5, rad=2)
c.r(14, 32, 114, 52, SALTW, ROSED, 2.5, rad=2)
for (a, b) in [((20, 60), (46, 90)), ((70, 56), (98, 84)), ((40, 100), (76, 110)), ((100, 62), (112, 94))]:
    c.l([a, b], ROSE, 2)
c.p([(44, 32), (84, 32), (88, 66), (40, 66)], (240, 236, 226, 255), ROSED, 1.5)
for y in (40, 48, 56): c.l([(50, y), (78, y)], (226, 214, 200, 255), 1.5)
c.e(20, 20, 32, 34, (255, 240, 220, 255), ROSED, 1.5); c.e(96, 20, 108, 34, (255, 240, 220, 255), ROSED, 1.5)
c.save('SaltAltar')

# ---- the bone choir
c = C()   # a choir stall built of bone: a seat between two armrests of long bones, a carved back, a hymn rest in front
c.r(16, 18, 112, 60, BONED, rad=4)
for x in range(22, 108, 10): c.l([(x, 22), (x, 56)], BONE, 4)
c.e(54, 12, 74, 30, BONEL, w=2); c.e(59, 17, 63, 22, (40, 36, 30, 255), w=0); c.e(65, 17, 69, 22, (40, 36, 30, 255), w=0)
c.r(18, 60, 110, 92, BONE, rad=3)
for x in (10, 104):
    c.r(x, 50, x + 14, 104, BONEL, rad=6); c.e(x - 2, 44, x + 16, 58, BONEL)
c.r(12, 104, 116, 116, BONED, rad=3)
c.r(40, 96, 88, 106, (120, 96, 70, 255), w=1.5)
c.save('ChoirStall')
c = C()   # the bone organ: pipes of long bones in a rank, rising to the middle, a keyboard of teeth, a skull at the crown
c.r(4, 86, 124, 124, BONED, rad=3)
n = 15
for i in range(n):
    x = 8 + i * 7.7; h = 66 - abs(i - n // 2) * 7
    c.r(x, 86 - h, x + 6, 88, BONE, BONED, 1.5, rad=3)
    c.e(x - 1, 84 - h, x + 7, 92 - h, BONEL, BONED, 1.5)
    c.e(x + 1.5, 70, x + 4.5, 76, (50, 44, 38, 255), w=0)
c.r(10, 98, 118, 112, BONEL, BONED, 2)
for x in range(12, 116, 6): c.l([(x, 99), (x, 111)], BONED, 1)
c.e(52, 2, 76, 22, BONEL, BONED, 2); c.e(56, 8, 62, 14, (40, 36, 30, 255), w=0); c.e(66, 8, 72, 14, (40, 36, 30, 255), w=0)
c.save('BoneOrgan')
c = C()   # the choirmaster's lectern: a stand of a whale's vertebrae, a great book of music open on it, a bone baton laid across
c.r(48, 70, 80, 122, BONE, rad=6)
for y in (78, 92, 106): c.e(42, y, 86, y + 12, BONEL, BONED, 2)
c.p([(16, 36), (112, 36), (104, 72), (24, 72)], BONED)
c.p([(22, 30), (62, 36), (62, 68), (26, 64)], (230, 222, 196, 255), w=1.5); c.p([(66, 36), (106, 30), (102, 64), (66, 68)], (230, 222, 196, 255), w=1.5)
for y in range(40, 64, 6):
    c.l([(28, y), (58, y + 2)], (120, 110, 100, 255), 0.8); c.l([(70, y + 2), (100, y)], (120, 110, 100, 255), 0.8)
c.l([(30, 24), (104, 46)], BONEL, 3)
c.save('BoneLectern')

# ---- the drowned garden
c = C()   # a sundial on its stone pillar, the gnomon green, the hours worn off, weed round its foot
c.r(44, 60, 84, 118, STONE, rad=2); c.r(36, 110, 92, 122, STONED, rad=2)
c.e(20, 20, 108, 70, STONE); c.e(28, 26, 100, 64, (196, 190, 176, 255), w=1.5)
for k in range(12):
    a = math.pi + k * math.pi / 11
    c.l([(64 + math.cos(a) * 30, 45 + math.sin(a) * 15), (64 + math.cos(a) * 36, 45 + math.sin(a) * 18)], STONED, 1.2)
c.p([(64, 45), (96, 45), (64, 22)], (90, 140, 120, 255))
for x in (30, 46, 82, 98): c.l([(x, 122), (x - 4, 100)], WEED, 3)
c.save('Sundial')
c = C()   # a stone urn on a plinth, its rim chipped, weed spilling over where flowers were
c.r(36, 92, 92, 122, STONE, rad=1); c.r(30, 88, 98, 96, STONED)
c.p([(28, 40), (100, 40), (90, 76), (70, 88), (58, 88), (38, 76)], STONE)
c.r(22, 32, 106, 44, (196, 190, 176, 255), rad=3)
for k in range(6):
    x = 26 + k * 15; c.l([(x, 34), (x + (k % 2) * 10 - 5, 6 + k % 3 * 6)], WEED, 4)
    c.l([(x, 40), (x - 6 + k * 2, 62 + k % 2 * 10)], MOSSD, 3)
c.save('GardenUrn')
c = C()   # a topiary peacock gone shaggy: clipped box grown out with weed, its tail still just there, on a square of stone
c.r(26, 104, 102, 122, STONED, rad=2)
c.e(14, 30, 114, 96, MOSS, MOSSD);
for k in range(9):
    a = math.pi * (1.05 + k * 0.1); c.l([(64, 80), (64 + math.cos(a) * 52, 76 + math.sin(a) * 44)], MOSSD, 2)
c.e(50, 54, 86, 106, (76, 110, 66, 255), MOSSD); c.e(62, 28, 82, 52, (76, 110, 66, 255), MOSSD)
c.p([(82, 38), (96, 42), (82, 46)], (150, 130, 70, 255))
for k in range(14):
    x = 18 + k * 7; c.l([(x, 60 + (k * 7) % 20), (x + 3, 50 + (k * 5) % 24)], WEED, 2)
c.save('Topiary')

# ---- the glass garden
c = C()   # a bell jar over a glass flower, its own small light inside, the jar's knob catching it
c.r(30, 108, 98, 122, (160, 200, 206, 255), GLASSE, 2, rad=3)
c.p([(28, 108), (28, 40), (40, 20), (64, 12), (88, 20), (100, 40), (100, 108)], GLASS, GLASSE, 2.5)
c.l([(64, 108), (64, 60)], (140, 210, 200, 255), 3)
for a in range(0, 360, 60):
    r = math.radians(a); c.p([(64, 56), (64 + math.cos(r) * 18, 56 + math.sin(r) * 12), (64 + math.cos(r + 0.5) * 12, 56 + math.sin(r + 0.5) * 8)], (210, 190, 240, 230), (150, 130, 190, 255), 1)
c.e(58, 50, 70, 62, GLOW, (200, 170, 80, 255), 1)
c.l([(40, 30), (36, 90)], (240, 252, 252, 200), 3)
c.e(58, 2, 70, 14, (200, 236, 240, 220), GLASSE, 2)
c.save('GlassCloche')
c = C()   # glass wind chimes hung from a crook: long tubes of coloured glass, a little light at the top
c.l([(30, 122), (30, 14), (60, 10), (92, 18)], (120, 130, 140, 255), 4)
c.e(84, 18, 100, 30, (200, 220, 226, 255), GLASSE, 2)
cols = [(200, 230, 240, 200), (220, 200, 240, 200), (240, 220, 190, 200), (200, 240, 210, 200), (240, 200, 210, 200)]
for i in range(5):
    x = 74 + i * 7; c.l([(92, 30), (x + 2, 44)], (160, 170, 180, 255), 1)
    c.r(x, 44, x + 5, 74 + (i * 13) % 34, cols[i], GLASSE, 1.2, rad=2)
c.e(88, 100, 96, 108, (220, 236, 240, 220), GLASSE, 1)
c.e(86, 12, 98, 22, GLOW, (200, 170, 80, 255), 1)
c.save('GlassChimes')
print('done')
