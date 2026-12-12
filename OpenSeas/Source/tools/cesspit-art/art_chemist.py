# The drowned chemist's (round 29 of the perfect cesspit): the locked medicine cabinet in the dispensary.
#   python art_chemist.py "<...>/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *

WOOD = (96, 58, 34, 255); WOODD = (66, 38, 22, 255); GLASS = (190, 220, 226, 255); BRASS = (214, 176, 90, 255)
BOTTLES = [(110, 70, 40, 255), (60, 120, 80, 255), (60, 80, 150, 255), (230, 230, 220, 255), (150, 40, 50, 255)]

def cabinet():
    c = C()
    c.r(8, 4, 120, 124, WOOD, rad=3)
    c.r(16, 10, 112, 18, (240, 240, 236, 255), w=1)                       # the label board, a red cross on it
    c.r(58, 8, 70, 20, (200, 40, 40, 255), ol=None, w=0); c.r(52, 11, 76, 17, (200, 40, 40, 255), ol=None, w=0)
    for row, y in enumerate((24, 56, 88)):
        c.r(14, y + 28, 114, y + 31, WOODD, ol=None, w=0)                  # the shelves
        for i in range(8):
            x = 18 + i * 12
            col = BOTTLES[(i + row * 3) % len(BOTTLES)]
            h = 14 + ((i * 7 + row * 5) % 10)
            c.r(x, y + 28 - h, x + 8, y + 28, col, w=1); c.r(x + 2, y + 24 - h, x + 6, y + 28 - h, (230, 220, 200, 255), w=1)
    c.r(12, 22, 64, 118, None, ol=BRASS, w=2); c.r(64, 22, 116, 118, None, ol=BRASS, w=2)   # the glass doors
    c.l([(20, 100), (34, 34)], (240, 250, 255, 255), 2); c.l([(72, 100), (86, 34)], (240, 250, 255, 255), 2)
    c.e(58, 66, 70, 78, BRASS, w=1)                                          # the lock
    c.save('MedicineCabinet')

cabinet()
print('ok')
