# Round 309 of the perfect cesspit: manna lichen in the drowned sky, the wandering lichen the wind tears loose and
# carries for miles and lets fall in drifts, three ways (Graphic_Random). 1x1.
#   MannaLichen/MannaLichenA.png  a small heap of the lumps, crinkled grey-white, a few rolled loose.
#   MannaLichen/MannaLichenB.png  a windrow of them, lying across the way the wind went.
#   MannaLichen/MannaLichenC.png  a drift heaped against nothing, its tail blown out behind.
#   python art_mannalichen.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'MannaLichen')
S = 4
OL = (40, 40, 36, 255)
L1, L2, L3 = (196, 194, 172, 255), (226, 224, 204, 255), (150, 152, 128, 255)
TINT = (176, 186, 150, 255)
SHADOW = (0, 0, 0, 55)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def lump(d, rnd, x, y, r):
    r *= 1.3
    pts = []
    n = 14
    for k in range(n):
        a = 2 * math.pi * k / n
        f = 1 + rnd.uniform(-0.18, 0.18) + (0.12 if k % 2 else 0)
        pts.append((x + math.cos(a) * r * f, y + math.sin(a) * r * 0.85 * f))
    d.ellipse(sc([(x - r * 0.8, y - r * 0.1), (x + r * 1.2, y + r * 1.1)]), fill=SHADOW)
    d.polygon(sc(pts), fill=rnd.choice((L1, L1, TINT)), outline=OL, width=int(1.3 * S))
    d.ellipse(sc([(x - r * 0.65, y - r * 0.6), (x + r * 0.2, y + r * 0.05)]), fill=L2)
    # the crinkles: little dark ticks and folds
    for k in range(int(r * 0.9)):
        a = rnd.uniform(0, 2 * math.pi); rr = rnd.uniform(0.2, 0.75) * r
        cx, cy = x + math.cos(a) * rr, y + math.sin(a) * rr * 0.85
        b = rnd.uniform(0, math.pi)
        d.line(sc([(cx - math.cos(b) * 1.4, cy - math.sin(b) * 1.0), (cx + math.cos(b) * 1.4, cy + math.sin(b) * 1.0)]), fill=L3, width=int(0.9 * S))


def heap(d, rnd, cx, cy, n, spread_x, spread_y, rmin, rmax):
    ps = []
    for k in range(n):
        ps.append((cx + rnd.uniform(-spread_x, spread_x), cy + rnd.uniform(-spread_y, spread_y), rnd.uniform(rmin, rmax)))
    ps.sort(key=lambda q: q[1])
    for (x, y, r) in ps: lump(d, rnd, x, y, r)


def a():
    im, d = new(); rnd = random.Random(91)
    heap(d, rnd, 62, 64, 9, 16, 10, 6, 9)
    for (x, y, r) in ((98, 92, 5), (30, 90, 4.5), (92, 40, 4)): lump(d, rnd, x, y, r)
    return im


def b():
    im, d = new(); rnd = random.Random(92)
    ps = []
    for k in range(13):
        t = k / 12
        ps.append((18 + t * 92 + rnd.uniform(-3, 3), 70 - math.sin(t * math.pi) * 10 + rnd.uniform(-5, 5), rnd.uniform(5, 8)))
    ps.sort(key=lambda q: q[1])
    for (x, y, r) in ps: lump(d, rnd, x, y, r)
    return im


def c():
    im, d = new(); rnd = random.Random(93)
    for k in range(7):
        t = k / 6
        lump(d, rnd, 96 - t * 60 + rnd.uniform(-3, 3), 40 + t * 22 + rnd.uniform(-3, 3), 3.5 + t * 1.5)
    heap(d, rnd, 40, 80, 8, 14, 8, 6.5, 9.5)
    return im


save(a(), 'MannaLichenA')
save(b(), 'MannaLichenB')
save(c(), 'MannaLichenC')
print('ok')
