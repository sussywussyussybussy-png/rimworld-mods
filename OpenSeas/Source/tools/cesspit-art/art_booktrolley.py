# Round 59 of the perfect cesspit: the library's returns trolley, a wooden book trolley with sloped shelves of books
# lying spine up, waiting to be put back, a handle at one end and castors.
#   python art_booktrolley.py "<...>/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *
import random
random.seed(59)

WOOD = (128, 86, 52, 255); DARK = (52, 36, 24, 255)
SPINES = [(140, 40, 40, 255), (40, 70, 120, 255), (50, 100, 60, 255), (150, 110, 40, 255), (90, 50, 90, 255), (110, 80, 60, 255), (30, 30, 34, 255)]

c = C()
for x, y in ((24, 22), (104, 22), (24, 106), (104, 106)): c.e(x - 7, y - 7, x + 7, y + 7, (40, 40, 44, 255), ol=DARK, w=1.5)   # castors
c.r(22, 20, 106, 108, WOOD, ol=DARK, w=3, rad=3)
c.l([(64, 22), (64, 106)], DARK, 3)                                                   # the spine of the trolley
for side in (0, 1):
    x0 = 26 if side == 0 else 67; x1 = 61 if side == 0 else 102
    y = 25
    while y < 102:
        h = random.randint(6, 9)
        if y + h > 103: break
        w = random.randint(26, x1 - x0)
        ox = x0 if side == 1 else x1 - w                                              # spines towards the middle
        col = random.choice(SPINES)
        c.r(ox, y, ox + w, y + h, col, ol=DARK, w=1)
        for gx in (ox + 3, ox + w - 4): c.l([(gx, y + 1.5), (gx, y + h - 1.5)], (214, 186, 110, 255), 1)   # gilt bands
        y += h + 1
c.r(40, 4, 88, 14, (176, 140, 90, 255), ol=DARK, w=2, rad=4)                          # the handle
c.l([(46, 14), (46, 20)], DARK, 3); c.l([(82, 14), (82, 20)], DARK, 3)
c.r(48, 110, 80, 122, (236, 230, 210, 255), ol=DARK, w=1.5)                           # the RETURNS card
c.l([(52, 116), (76, 116)], (120, 40, 40, 255), 2)
c.save('BookTrolley')
print('ok')
