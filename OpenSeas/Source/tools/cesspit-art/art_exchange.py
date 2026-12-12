# The drowned telephone exchange's apparatus room (round 21 of the perfect cesspit): a rack of relays, quiet by day and
# live at night, clicking, its lamps flickering as calls go through that nobody placed.
#   python art_exchange.py "<...>/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *
import random

FRAME = (60, 64, 70, 255); FRAMED = (40, 42, 46, 255); RELAY = (150, 120, 70, 255); COPPER = (190, 110, 60, 255)
WIRE = [(200, 60, 60, 255), (60, 120, 200, 255), (230, 220, 200, 255), (70, 160, 90, 255)]

def rack(live):
    random.seed(5); c = C()
    if live: c.e(0, 0, 128, 128, (255, 190, 90, 45), ol=None, w=0)
    c.r(10, 2, 118, 126, FRAMED, rad=2)
    for y in range(8, 112, 14):
        c.r(14, y, 114, y + 10, FRAME, w=1)
        for x in range(18, 110, 9):
            c.r(x, y + 2, x + 6, y + 8, RELAY if random.random() > 0.1 else COPPER, w=1)
            if live and random.random() < 0.3: c.e(x + 1, y + 3, x + 5, y + 7, (255, 210, 90, 255), ol=None, w=0)
    for k in range(6):                                                   # the cords hanging down the side
        x = 112 + (k % 2) * 3; c.l([(x, 10 + k * 12), (x - 2, 118)], random.choice(WIRE), 2)
    c.r(14, 112, 114, 124, FRAME, w=2)
    lamp = (255, 200, 80, 255) if live else (90, 70, 40, 255)
    for x in range(20, 110, 12): c.e(x, 114, x + 6, 120, lamp, ol=None, w=0)
    c.save('RelayRackLive' if live else 'RelayRack')

rack(False); rack(True)
print('ok')
