# Round 280 of the perfect cesspit: lichen grown thick on the aurora's dark floor, fed by the lights, three ways
# (Graphic_Random). 1x1.
#   LichenMat/LichenMatA.png  a low cushion of pale grey-green branching lichen, like a heap of tiny antlers.
#   LichenMat/LichenMatB.png  two cushions, one with little red caps on its stalks, a frost of pale crust round them.
#   LichenMat/LichenMatC.png  lichen round a flat stone, a bite torn out of it and two cloven prints where something grazed.
#   python art_lichenmat.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'LichenMat')
S = 4
OL = (28, 34, 32, 255)
L1, L2, L3 = (196, 212, 186, 255), (150, 172, 146, 255), (228, 236, 214, 255)
RED = (196, 56, 46, 255)
CRUST = (180, 190, 176, 160)
STONE, STONE2 = (120, 116, 112, 255), (92, 88, 86, 255)
PRINT = (40, 40, 44, 150)
SHADOW = (10, 14, 14, 70)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def tuft(d, rnd, x, y, r, red=False):
    # one spongy tuft seen from above: a knot of little rounded lobes, pale on top, the gaps between them shadowed
    LO = (112, 134, 112, 255)
    for k in range(9):
        a, q = rnd.uniform(0, 2 * math.pi), rnd.uniform(0, r * 0.7)
        lx, ly, lr = x + math.cos(a) * q, y + math.sin(a) * q, rnd.uniform(r * 0.3, r * 0.5)
        d.ellipse(sc([(lx - lr, ly - lr), (lx + lr, ly + lr)]), fill=L1, outline=LO, width=int(0.9 * S))
        d.ellipse(sc([(lx - lr * 0.6, ly - lr * 0.7), (lx, ly - lr * 0.1)]), fill=L3)
        if red and rnd.random() < 0.22:
            d.ellipse(sc([(lx - 1.6, ly - 1.6), (lx + 1.6, ly + 1.6)]), fill=RED, outline=OL, width=int(0.7 * S))


def cushion(d, rnd, cx, cy, rx, ry, n, rmin, rmax, red=False):
    d.ellipse(sc([(cx - rx - 2, cy - ry + 2), (cx + rx + 4, cy + ry + 6)]), fill=SHADOW)
    d.ellipse(sc([(cx - rx, cy - ry), (cx + rx, cy + ry)]), fill=L2, outline=OL, width=int(1.6 * S))
    pts = []
    for k in range(n):
        u, v = rnd.uniform(-1, 1), rnd.uniform(-1, 1)
        if u * u + v * v > 0.8:
            continue
        pts.append((cx + u * rx * 0.85, cy + v * ry * 0.85))
    pts.sort(key=lambda p: p[1])
    for x, y in pts:
        tuft(d, rnd, x, y, rnd.uniform(rmin, rmax), red)


def a():
    im, d = new()
    cushion(d, random.Random(2), 64, 64, 40, 30, 110, 6, 9)
    return im


def b():
    im, d = new()
    for k, (x, y, r) in enumerate(((30, 40, 6), (96, 34, 5), (100, 100, 6), (26, 98, 5), (64, 112, 4))):
        d.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=CRUST)
    cushion(d, random.Random(5), 48, 56, 28, 22, 70, 5, 7.5)
    cushion(d, random.Random(9), 84, 82, 24, 18, 55, 5, 7, red=True)
    return im


def c():
    im, d = new()
    cushion(d, random.Random(13), 64, 66, 42, 32, 110, 6, 8.5)
    # the flat stone in it
    d.polygon(sc([(48, 50), (72, 44), (84, 58), (74, 74), (52, 72)]), fill=STONE, outline=OL, width=int(1.8 * S))
    d.line(sc([(56, 58), (74, 54)]), fill=STONE2, width=int(1.4 * S))
    # the bite torn out of the mat, bare dark floor showing
    d.polygon(sc([(80, 80), (90, 76), (100, 82), (98, 92), (86, 94), (78, 88)]), fill=(110, 112, 104, 255), outline=(78, 92, 78, 255))
    for (x, y) in ((84, 84), (93, 88)):
        d.line(sc([(x, y), (x + 3, y - 2)]), fill=(150, 172, 146, 255), width=int(1.2 * S))
    # cloven prints beyond it
    for (x, y) in ((106, 106), (92, 114)):
        d.ellipse(sc([(x - 4.4, y - 5), (x - 0.8, y + 5)]), fill=PRINT)
        d.ellipse(sc([(x + 0.8, y - 5), (x + 4.4, y + 5)]), fill=PRINT)
    return im


save(a(), 'LichenMatA')
save(b(), 'LichenMatB')
save(c(), 'LichenMatC')
print('ok')
