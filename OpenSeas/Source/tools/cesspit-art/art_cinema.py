# The drowned cinema's foyer and balcony (round 18 of the perfect cesspit): a film poster in its lightbox (dark by day, lit
# at night), the gilt front of the balcony, the paybox and the sweet kiosk.
#   python art_cinema.py "<...>/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *
import random

GILT = (222, 178, 74, 255); GILTD = (160, 118, 40, 255); RED = (150, 30, 44, 255); REDD = (96, 16, 30, 255)
CHROME = (190, 196, 204, 255); NAVY = (28, 32, 54, 255)

def poster(lit, seed=3):
    random.seed(seed); c = C()
    if lit: c.e(0, 0, 128, 128, (255, 240, 200, 50), ol=None, w=0)
    c.r(14, 4, 114, 124, CHROME, rad=3)
    bg = (70, 40, 90, 255) if not lit else (130, 80, 170, 255)
    c.r(20, 10, 108, 118, bg, w=2)
    sky = (40, 60, 110, 255) if not lit else (80, 120, 200, 255)
    c.r(24, 14, 104, 74, sky, ol=None, w=0)
    c.e(56, 22, 96, 62, (240, 230, 200, 255) if lit else (150, 140, 120, 255), ol=None, w=0)      # the moon
    c.p([(24, 74), (44, 44), (58, 62), (74, 40), (104, 74)], (20, 24, 36, 255), ol=None, w=0)      # two figures, a silhouette
    c.r(26, 80, 102, 96, (240, 200, 90, 255) if lit else (150, 120, 60, 255), w=2)                 # the title, in letters nobody can read
    for x in range(30, 98, 8): c.l([(x, 86), (x + 4, 90)], (90, 40, 30, 255), 2)
    for y in (102, 108): c.l([(30, y), (98, y)], (220, 210, 190, 255) if lit else (140, 130, 120, 255), 2)
    c.save('FilmPosterLit' if lit else 'FilmPoster')

def balcony():
    c = C()
    c.r(0, 40, 128, 108, GILT, w=3)
    c.l([(0, 48), (128, 48)], GILTD, 3); c.l([(0, 100), (128, 100)], GILTD, 3)
    for x in range(8, 128, 24):
        c.e(x, 56, x + 16, 92, GILTD, w=2)                              # garlands and cartouches in the plaster
        c.e(x + 4, 64, x + 12, 84, (250, 222, 140, 255), ol=None, w=0)
    c.r(0, 20, 128, 40, RED, w=2)                                          # the velvet of the balcony's ledge
    c.save('BalconyFront')

def paybox():
    c = C()
    c.r(14, 30, 114, 120, (40, 40, 48, 255), rad=6)
    c.r(8, 8, 120, 30, RED, rad=4); c.r(14, 12, 114, 26, (250, 220, 120, 255), w=2)
    for x in range(20, 110, 10): c.e(x, 15, x + 6, 22, (255, 250, 210, 255), ol=None, w=0)   # the bulbs round the sign
    c.r(26, 40, 102, 86, (180, 220, 230, 160), ol=CHROME, w=3)
    c.e(56, 72, 72, 86, (20, 20, 24, 255), w=2)
    c.r(20, 92, 108, 102, CHROME, w=2)
    c.r(40, 94, 52, 100, (240, 120, 120, 255), ol=None, w=0); c.r(60, 94, 72, 100, (240, 120, 120, 255), ol=None, w=0)   # tickets
    c.save('CinemaPaybox')

def kiosk():
    c = C()
    c.r(6, 54, 122, 120, (120, 30, 40, 255), rad=4)                      # the counter
    c.r(6, 50, 122, 60, CHROME, w=2)
    c.r(12, 64, 116, 110, (200, 230, 240, 120), ol=CHROME, w=2)          # the glass case of sweets
    random.seed(11)
    for i in range(14):
        x = 16 + (i % 7) * 14; y = 70 + (i // 7) * 18
        c.r(x, y, x + 10, y + 12, random.choice([(230, 80, 80, 255), (240, 200, 80, 255), (120, 200, 120, 255), (200, 120, 220, 255)]), w=1)
    for x in (16, 52, 88):                                                  # boxes of popcorn on top
        c.p([(x, 50), (x + 24, 50), (x + 20, 22), (x + 4, 22)], (240, 240, 236, 255), w=2)
        for k in range(3): c.l([(x + 6 + k * 6, 48), (x + 5 + k * 6, 24)], (210, 40, 40, 255), 3)
        for k in range(4): c.e(x + 2 + k * 5, 12, x + 10 + k * 5, 24, (255, 244, 200, 255), w=1)
    c.save('CinemaKiosk')

poster(False); poster(True); balcony(); paybox(); kiosk()
print('ok')
