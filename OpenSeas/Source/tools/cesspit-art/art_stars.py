# The drowned observatory's floor stars (round 16 of the perfect cesspit): a point of light set in the slate, and the same
# burning brighter at night.
#   python art_stars.py "<...>/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *

def star(bright):
    c = C()
    halo = (200, 220, 255, 70 if bright else 40)
    c.e(34, 34, 94, 94, halo, ol=None, w=0)
    if bright: c.e(22, 22, 106, 106, (200, 220, 255, 28), ol=None, w=0)
    c.e(52, 52, 76, 76, (40, 46, 60, 255), ol=None, w=0)          # its socket in the slate
    core = (255, 255, 240, 255) if bright else (210, 226, 245, 255)
    r = 20 if bright else 15
    c.p([(64, 64 - r * 2), (68, 60), (64 + r * 2, 64), (68, 68), (64, 64 + r * 2), (60, 68), (64 - r * 2, 64), (60, 60)], core, ol=None, w=0)
    c.e(57, 57, 71, 71, (255, 255, 255, 255), ol=None, w=0)
    c.save('FloorStarBright' if bright else 'FloorStar')

star(False); star(True)
print('ok')
