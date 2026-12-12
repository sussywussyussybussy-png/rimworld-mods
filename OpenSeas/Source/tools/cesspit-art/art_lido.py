# The drowned lido (round 27 of the perfect cesspit): the art-deco lamp standards round the pool, dark by day and lit at
# night, and the ice-cream kiosk on the terrace.
#   python art_lido.py "<...>/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *

WHITE = (240, 240, 236, 255); CREAM = (236, 226, 200, 255); TEAL = (60, 160, 170, 255); PINK = (240, 150, 170, 255)
CHROME = (196, 204, 212, 255); NAVY = (40, 60, 110, 255)

def lamp(lit):
    c = C()
    if lit: c.e(14, -10, 114, 90, (255, 240, 200, 70), ol=None, w=0)
    c.r(56, 30, 72, 120, WHITE, w=2)                                      # the column, fluted
    for x in (60, 64, 68): c.l([(x, 34), (x, 116)], (200, 200, 196, 255), 1)
    c.r(46, 112, 82, 124, WHITE, rad=2)
    c.l([(64, 34), (32, 22)], CHROME, 3); c.l([(64, 34), (96, 22)], CHROME, 3)
    glass = (255, 246, 210, 255) if lit else (150, 160, 170, 255)
    for x in (32, 96):
        c.e(x - 12, 6, x + 12, 30, glass, ol=CHROME, w=2)                 # the globes
    c.e(52, 0, 76, 26, glass, ol=CHROME, w=2)
    c.save('PoolLampLit' if lit else 'PoolLamp')

def kiosk():
    c = C()
    c.r(14, 40, 114, 122, WHITE, rad=4)
    for i in range(7):                                                      # the striped awning
        c.p([(10 + i * 16, 20), (26 + i * 16, 20), (26 + i * 16, 42), (10 + i * 16, 42)], PINK if i % 2 == 0 else WHITE, w=1)
    c.r(8, 14, 120, 22, TEAL, rad=2)
    c.r(24, 52, 104, 90, (200, 230, 236, 140), ol=CHROME, w=2)              # the window
    for i, col in enumerate(((250, 230, 180, 255), (240, 170, 190, 255), (170, 120, 80, 255), (200, 240, 200, 255))):
        x = 32 + i * 18
        c.p([(x, 84), (x + 10, 84), (x + 5, 100)], (220, 170, 100, 255), w=1)   # cones
        c.e(x - 1, 74, x + 11, 86, col, w=1)
    c.r(24, 100, 104, 108, NAVY, w=1)
    c.save('IceCreamKiosk')

lamp(False); lamp(True); kiosk()
print('ok')
