# Round 56 of the perfect cesspit: an iron bedstead for the cottages (the lighthouse keeper's, the beekeeper's), the
# beds there being all of them somewhere else's (the weather station's bunks, the aquarium's tank bed).
#   python art_bedstead.py "<...>/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *

IRON = (56, 58, 64, 255); BRASS = (206, 170, 90, 255); QUILT = [(176, 70, 70, 255), (220, 196, 120, 255), (90, 120, 170, 255), (120, 160, 110, 255)]

c = C()
c.r(30, 6, 98, 122, (236, 232, 220, 255), ol=IRON, w=3, rad=2)                     # the frame and the sheet
c.r(36, 12, 92, 34, (246, 244, 238, 255), ol=(180, 176, 166, 255), w=1.5, rad=6)     # the pillow, plumped
for i in range(4):
    for j in range(5):
        y0 = 42 + j * 15; x0 = 33 + i * 15
        c.r(x0, y0, x0 + 15, y0 + 15, QUILT[(i + j) % 4], ol=(120, 100, 90, 255), w=1)   # the patchwork quilt
c.l([(30, 40), (98, 40)], (200, 196, 186, 255), 3)                                   # the sheet turned down
for x in (30, 98):
    c.e(x - 6, 0, x + 6, 12, BRASS, ol=IRON, w=2); c.e(x - 6, 116, x + 6, 128, BRASS, ol=IRON, w=2)   # the knobs
c.save('IronBedstead')
print('ok')
