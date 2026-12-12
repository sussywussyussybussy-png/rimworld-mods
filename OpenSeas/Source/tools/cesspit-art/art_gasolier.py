# Round 35 of the perfect cesspit: the gasolier, a brass gas chandelier hanging over the shop floors of the tailor's, the
# chemist's, the department store and the garage office: its three glass shades grey by day, and lit at night.
#   python art_gasolier.py "<...>/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *
import math

BRASS = (200, 160, 80, 255); BRASSD = (140, 104, 44, 255)

def gasolier(lit):
    c = C()
    if lit: c.e(10, 10, 118, 118, (255, 226, 150, 60), ol=None, w=0)
    c.e(56, 56, 72, 72, BRASS, ol=BRASSD, w=2)                                  # the boss, from above
    for k in range(3):
        a = math.radians(90 + k * 120)
        x, y = 64 + 38 * math.cos(a), 64 - 38 * math.sin(a)
        c.l([(64, 64), (x, y)], BRASSD, 4); c.l([(64, 64), (x, y)], BRASS, 2)  # the arms
        shade = (255, 244, 200, 255) if lit else (170, 176, 170, 255)
        c.e(x - 14, y - 14, x + 14, y + 14, shade, ol=BRASSD, w=2)              # the shades, tulip glass
        c.e(x - 6, y - 6, x + 6, y + 6, (255, 255, 240, 255) if lit else (130, 136, 130, 255), ol=None, w=0)
    c.save('GasolierLit' if lit else 'Gasolier')

gasolier(False); gasolier(True)
print('ok')
