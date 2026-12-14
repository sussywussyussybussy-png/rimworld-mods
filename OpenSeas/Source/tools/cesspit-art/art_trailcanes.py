# Round 350 of the perfect cesspit: the route canes across the brinicle field's salt flat (Graphic_Random, 128x128).
#   TrailCanes/TrailCanes{A,B,C}.png  a bamboo cane stuck in the salt with a black rag flag on it, as polar parties mark a
#   safe way: standing, flag streaming; leaning, the flag torn to a rag; blown down, lying on the salt with its flag.
#   Each with a little drift of salt piled on its windward side.
#   python art_trailcanes.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image, ImageDraw

ROOT = sys.argv[1]
S = 4
OL = (28, 26, 26, 255)
CANE, CANEH = (196, 168, 96, 255), (226, 206, 140, 255)
FLAG, FLAGH = (34, 32, 36, 255), (70, 66, 74, 255)
SALT = (246, 246, 240, 230)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def save(im, name):
    os.makedirs(os.path.join(ROOT, 'TrailCanes'), exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, 'TrailCanes', name + '.png'))


def drift(d, x, y, w=9):
    d.ellipse(sc([(x - w, y - 3), (x + w * 0.6, y + 4)]), fill=SALT, outline=(214, 214, 206, 255), width=S)


def cane(d, x0, y0, x1, y1):
    d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=int(4.2 * S))
    d.line(sc([(x0, y0), (x1, y1)]), fill=CANE, width=int(2.4 * S))
    n = 4
    for i in range(1, n):                                       # the joints
        t = i / n
        x, y = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
        d.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=CANEH, outline=OL, width=S)


def flag(d, x, y, pts):
    poly = [(x + px, y + py) for px, py in pts]
    d.polygon(sc(poly), fill=FLAG)
    d.line(sc(poly + [poly[0]]), fill=OL, width=int(1.6 * S))
    d.line(sc([poly[0], poly[len(poly) // 2]]), fill=FLAGH, width=S)


# A: standing, seen from above and a little to the side: the shadow down-wind, the flag streaming
im, d = new()
d.line(sc([(62, 96), (96, 70)]), fill=(0, 0, 0, 45), width=int(3 * S))          # its shadow
drift(d, 60, 98)
cane(d, 62, 98, 66, 24)
flag(d, 66, 26, [(0, 0), (22, 4), (18, 9), (26, 14), (0, 16)])
save(im, 'TrailCanesA')
# B: leaning, the flag torn to a rag
im, d = new()
d.line(sc([(56, 98), (90, 80)]), fill=(0, 0, 0, 45), width=int(3 * S))
drift(d, 54, 100, 11)
cane(d, 56, 100, 76, 30)
flag(d, 75, 33, [(0, 0), (14, 6), (9, 8), (12, 12), (2, 11)])
save(im, 'TrailCanesB')
# C: blown down, lying on the salt, its flag spread
im, d = new()
drift(d, 30, 74, 8)
d.line(sc([(30, 74 + 3), (100, 52 + 3)]), fill=(0, 0, 0, 45), width=int(3 * S))
cane(d, 30, 74, 100, 52)
flag(d, 92, 54, [(0, 0), (6, 14), (-6, 22), (-14, 10)])
save(im, 'TrailCanesC')
print('ok')
