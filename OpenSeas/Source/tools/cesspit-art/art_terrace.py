# The terraced houses (round 8 of the perfect cesspit), for every town layer that has streets of them round it: the
# parlour grate, the aspidistra in the front window, the kitchen range, the kitchen table, the mangle in the yard.
#   python art_terrace.py "<...>/Source/staged/files/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *
IRON = (50, 50, 56, 255); BRASS = (214, 178, 84, 255); TILE = (120, 150, 140, 255); OILCLOTH = (200, 70, 70, 255)

c = C()   # the parlour grate: a little cast-iron fireplace, tiled cheeks, a clock and two china dogs on the mantel
c.r(4, 12, 124, 30, (120, 84, 54, 255), rad=2)
c.e(30, 4, 46, 20, (240, 236, 220, 255), w=1.5); c.e(84, 4, 98, 20, (240, 236, 220, 255), w=1.5); c.r(56, 2, 72, 24, WOODD, rad=3, w=1.5); c.e(58, 6, 70, 18, (240, 236, 220, 255), w=1)
c.r(14, 30, 114, 118, TILE); c.r(36, 40, 92, 110, IRON); c.r(44, 70, 84, 104, (30, 30, 34, 255), w=1.5)
for x in range(48, 82, 6): c.l([(x, 72), (x, 102)], (80, 80, 88, 255), 2)
c.r(14, 112, 114, 124, (150, 140, 130, 255), w=1.5)
c.save('ParlourGrate')

c = C()   # the aspidistra: in a brass pot on a little bamboo table in the front window, as in every front window
c.e(30, 70, 98, 120, (190, 160, 110, 255)); c.e(44, 60, 84, 96, BRASS)
for a, b in [((64, 70), (20, 20)), ((64, 70), (108, 24)), ((64, 70), (34, 6)), ((64, 70), (94, 8)), ((64, 70), (8, 54)), ((64, 70), (120, 56)), ((64, 70), (64, 2))]:
    c.p([a, (b[0] - 6, b[1] + 4), b, (b[0] + 6, b[1] + 4)], (60, 110, 60, 255), w=1.5)
c.save('Aspidistra')

c = C()   # the kitchen range: black-leaded, the oven door, the hob with a kettle and a pan, a rag rug in front
c.r(6, 8, 122, 84, IRON, rad=2); c.r(14, 16, 54, 76, (70, 70, 78, 255), w=1.5); c.e(28, 40, 40, 52, BRASS, w=1)
c.r(62, 16, 114, 50, (36, 36, 40, 255), w=1.5); c.e(66, 18, 90, 42, (90, 90, 96, 255), w=1.5); c.l([(88, 26), (98, 22)], OL, 3)
c.e(92, 22, 112, 42, (120, 120, 128, 255), w=1.5)
c.r(62, 56, 114, 78, (200, 90, 40, 255), w=1.5)
c.r(14, 92, 114, 122, (160, 110, 120, 255), rad=8, w=1.5)
for y in (100, 108, 116): c.l([(22, y), (106, y)], (120, 140, 170, 255), 2)
c.save('KitchenRange')

c = C()   # the kitchen table: red check oilcloth, a brown teapot under a cosy, a loaf on its board, a jam jar of flowers
c.r(6, 24, 122, 104, OILCLOTH, rad=3)
for x in range(6, 122, 12): c.l([(x, 24), (x, 104)], (230, 220, 210, 255), 2)
for y in range(24, 104, 12): c.l([(6, y), (122, y)], (230, 220, 210, 255), 2)
c.e(20, 40, 52, 72, (150, 60, 90, 255)); c.r(60, 44, 100, 66, (200, 160, 100, 255), rad=4); c.e(64, 46, 96, 64, (220, 180, 120, 255), w=1)
c.r(30, 78, 44, 96, (210, 230, 236, 200), w=1.5); c.e(28, 72, 36, 80, (240, 220, 80, 255), w=1); c.e(38, 72, 46, 80, (220, 120, 160, 255), w=1)
c.save('KitchenTable')

c = C()   # the mangle: an iron mangle in the yard, its great wheel, the wooden rollers, a sheet half through it
c.r(20, 20, 108, 108, (60, 60, 66, 255), rad=4); c.r(30, 40, 98, 56, (220, 200, 150, 255), w=2); c.r(30, 62, 98, 78, (220, 200, 150, 255), w=2)
c.e(96, 4, 126, 34, None, ol=IRON, w=4); c.l([(111, 19), (98, 48)], IRON, 4)
c.p([(36, 56), (92, 56), (96, 120), (32, 120)], (244, 244, 240, 255), w=1.5)
c.save('Mangle')
print('ok')
