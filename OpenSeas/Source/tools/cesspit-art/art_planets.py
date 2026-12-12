# Round 50 of the perfect cesspit: the planet walk down the approach to the drowned planetarium, the planets of a sky
# that never was, each a painted globe on a stone plinth (Graphic_Random: six of them, in PlanetPlinth/), and the sun at
# the head of the walk, a great gilt globe on a broad plinth.
#   python art_planets.py "<...>/Textures/OpenSeas/Cesspit/Features"
import sys, os, math
from furniture_base import *

STONE = (176, 172, 160, 255); STONED = (130, 126, 116, 255); STONEL = (200, 196, 186, 255)

def plinth(c, m=22):
    c.r(m, m, 128 - m, 128 - m, STONE, ol=STONED, w=3, rad=3)
    c.r(m + 6, m + 6, 122 - m, 122 - m, STONEL, ol=None, w=0, rad=2)

def globe(c, r, base, dark, bands=(), ring=None, moons=(), spots=()):
    cx = cy = 64
    if ring: c.e(cx - r - 16, cy - 8, cx + r + 16, cy + 8, None, ol=ring, w=4)
    c.e(cx - r, cy - r, cx + r, cy + r, base, ol=dark, w=3)
    for (y, h, col) in bands:
        c.r(cx - r + 4 + abs(y) // 3, cy + y - h // 2, cx + r - 4 - abs(y) // 3, cy + y + h // 2, col, ol=None, w=0, rad=h // 2)
    for (x, y, s, col) in spots: c.e(cx + x - s, cy + y - s, cx + x + s, cy + y + s, col, ol=None, w=0)
    sh = tuple((v + 255) // 2 for v in base[:3]) + (255,)
    c.e(cx - r * 0.55, cy - r * 0.7, cx - r * 0.1, cy - r * 0.35, sh, ol=None, w=0)                       # the shine
    if ring: c.l([(cx - r - 14, cy + 2), (cx + r + 14, cy + 2)], ring, 3)
    for (a, d, s, col) in moons:
        mx, my = cx + d * math.cos(math.radians(a)), cy - d * math.sin(math.radians(a))
        c.l([(cx, cy), (mx, my)], (150, 130, 80, 255), 2)                                               # on its wire
        c.e(mx - s, my - s, mx + s, my + s, col, ol=dark, w=2)

D = os.path.join(sys.argv[1], 'PlanetPlinth')
os.makedirs(D, exist_ok=True)
specs = {
    'A': dict(r=26, base=(120, 170, 200, 255), dark=(50, 80, 110, 255), bands=((-10, 8, (160, 200, 220, 255)), (8, 6, (90, 130, 170, 255)))),
    'B': dict(r=22, base=(210, 120, 90, 255), dark=(120, 60, 40, 255), ring=(220, 200, 150, 255)),
    'C': dict(r=30, base=(200, 180, 120, 255), dark=(120, 100, 60, 255), bands=((-14, 6, (170, 130, 90, 255)), (-2, 8, (230, 210, 160, 255)), (12, 6, (160, 120, 80, 255))), moons=((40, 40, 6, (220, 220, 220, 255)), (200, 38, 5, (200, 160, 220, 255)))),
    'D': dict(r=18, base=(150, 210, 150, 255), dark=(70, 120, 70, 255), spots=((-6, 4, 5, (90, 160, 100, 255)), (8, -6, 4, (110, 180, 120, 255))), moons=((120, 34, 5, (240, 240, 200, 255)),)),
    'E': dict(r=24, base=(170, 130, 200, 255), dark=(90, 60, 120, 255), bands=((0, 10, (200, 170, 230, 255)),), ring=(170, 200, 220, 255)),
    'F': dict(r=14, base=(220, 220, 230, 255), dark=(120, 120, 140, 255), spots=((-4, -2, 3, (170, 170, 190, 255)), (5, 5, 2, (160, 160, 180, 255)))),
}
for k, s in specs.items():
    c = C(); plinth(c); globe(c, **s)
    c.save(os.path.join('PlanetPlinth', 'PlanetPlinth' + k))

c = C()   # the sun at the head of the walk: a gilt globe on a broad plinth, rays round it
plinth(c, 10)
for a in range(0, 360, 30):
    x, y = 64 + 46 * math.cos(math.radians(a)), 64 + 46 * math.sin(math.radians(a))
    c.l([(64, 64), (x, y)], (200, 150, 50, 255), 5)
c.e(26, 26, 102, 102, (240, 190, 70, 255), ol=(160, 110, 30, 255), w=3)
c.e(40, 38, 62, 56, (255, 236, 170, 255), ol=None, w=0)
c.save('PlanetSun')
print('ok')
