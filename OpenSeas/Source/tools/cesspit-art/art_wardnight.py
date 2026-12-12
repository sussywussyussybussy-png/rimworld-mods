# Round 47 of the perfect cesspit: the drowned hospital's ward table at night. The flowers are taken out of the wards
# at night, as they always were; a green-shaded lamp is lit on the table for the night nurse, the night report open
# beside it. (The day table is art_hospital.py's WardTable.)
#   python art_wardnight.py "<...>/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *

CREAMG = (226, 222, 200, 255)

c = C()
c.r(6, 34, 122, 94, (200, 176, 140, 255), rad=3); c.r(12, 40, 116, 88, (214, 192, 158, 255), w=1)
c.e(4, 34, 60, 90, (255, 236, 160, 110), ol=None, w=0)                        # its pool of light on the scrubbed top
c.e(12, 42, 52, 82, (255, 240, 180, 120), ol=None, w=0)
c.e(20, 50, 44, 74, (40, 120, 70, 255), ol=(20, 70, 40, 255), w=2)            # the green shade, from above
c.e(28, 56, 36, 66, (255, 250, 220, 255), ol=None, w=0)                       # the bulb under it
c.r(60, 46, 76, 74, (210, 230, 240, 200), w=1.5)                              # the water jug and glasses stay
for x in [84, 96]: c.e(x - 5, 52, x + 5, 62, (220, 236, 244, 200), w=1)
c.r(48, 72, 110, 88, CREAMG, w=1); c.l([(79, 72), (79, 88)], (150, 140, 120, 255), 1)   # the night report, open
for y in (77, 82): c.l([(52, y), (75, y)], (90, 90, 110, 255), 1); c.l([(83, y), (106, y)], (90, 90, 110, 255), 1)
c.save('WardTableNight')
print('ok')
