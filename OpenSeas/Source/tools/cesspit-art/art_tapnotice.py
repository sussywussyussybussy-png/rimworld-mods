# Round 60 of the perfect cesspit: the upturned aquarium's notice, an enamel plate on an iron post by the glass,
# PLEASE DO NOT TAP ON THE GLASS, with a tapping finger struck through in red. It faces the tank: it is for whoever is
# inside.
#   python art_tapnotice.py "<...>/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *

IRON = (50, 54, 60, 255); BLUE = (34, 62, 128, 255); ENAMEL = (238, 240, 236, 255); RED = (196, 40, 40, 255)

c = C()
c.e(54, 108, 74, 120, (40, 40, 44, 255), ol=IRON, w=1)                               # the foot
c.r(60, 62, 68, 114, IRON, ol=IRON, w=1)                                             # the post
c.r(14, 10, 114, 70, ENAMEL, ol=BLUE, w=5, rad=8)                                    # the enamel plate
c.r(21, 17, 107, 63, ENAMEL, ol=BLUE, w=1.5, rad=5)
for y, x1 in ((24, 70), (31, 64), (38, 70), (45, 58)):                               # the words, too small to read
    for x in range(26, x1, 7): c.l([(x, y), (x + 4, y)], BLUE, 3)
# the pictogram: a finger tapping a pane, struck through
c.e(74, 20, 110, 60, ENAMEL, ol=RED, w=3)
c.r(80, 24, 84, 56, (160, 200, 220, 255), ol=BLUE, w=1)                             # the pane
c.r(88, 36, 104, 44, (236, 200, 170, 255), ol=(120, 80, 60, 255), w=1.5, rad=3)     # the finger
c.l([(86, 30), (86, 34)], BLUE, 1.5); c.l([(86, 46), (86, 50)], BLUE, 1.5)           # the taps
c.l([(80, 54), (104, 26)], RED, 3)
c.save('TapNotice')
print('ok')
