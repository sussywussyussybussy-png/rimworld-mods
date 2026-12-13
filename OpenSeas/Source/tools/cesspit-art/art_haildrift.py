# Round 277 of the perfect cesspit: hail come down out of the drowned sky's rain, three ways (Graphic_Random). 1x1.
#   HailDrift/HailDriftA.png  a low drift of round hailstones heaped in the dust, a few bounced out round it.
#   HailDrift/HailDriftB.png  a scatter of big stones, one split to show its rings of ice like an onion.
#   HailDrift/HailDriftC.png  a long drift banked against a lost thing, a single shoe, half buried in the stones.
#   python art_haildrift.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'HailDrift')
S = 4
OL = (34, 40, 56, 255)
ICE, ICE2, ICE3 = (226, 236, 248, 255), (176, 196, 222, 255), (255, 255, 255, 255)
RING = (150, 176, 210, 255)
SHOE, SHOE2 = (120, 70, 50, 255), (84, 48, 34, 255)
SHADOW = (20, 24, 40, 70)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def stone(d, x, y, r):
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=ICE, outline=OL, width=int(1.2 * S))
    d.ellipse(sc([(x - r * 0.1, y - r * 0.1), (x + r * 0.8, y + r * 0.8)]), fill=ICE2)
    d.ellipse(sc([(x - r * 0.6, y - r * 0.6), (x - r * 0.1, y - r * 0.15)]), fill=ICE3)


def heap(d, rnd, cx, cy, rx, ry, n, rmin, rmax):
    d.ellipse(sc([(cx - rx - 4, cy - ry * 0.3), (cx + rx + 4, cy + ry + 4)]), fill=SHADOW)
    pts = []
    for k in range(n):
        u, v = rnd.uniform(-1, 1), rnd.uniform(-1, 1)
        if u * u + v * v > 1:
            continue
        h = 1 - (u * u + v * v)
        pts.append((cx + u * rx, cy + v * ry - h * ry * 0.8, rnd.uniform(rmin, rmax)))
    pts.sort(key=lambda p: p[1])
    for x, y, r in pts:
        stone(d, x, y, r)


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(3)
    heap(d, rnd, 64, 72, 36, 18, 90, 3, 5)
    for k in range(8):
        stone(d, rnd.uniform(14, 114), rnd.choice([rnd.uniform(40, 50), rnd.uniform(96, 108)]), rnd.uniform(2.6, 3.6))
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(7)
    d.ellipse(sc([(14, 80), (114, 106)]), fill=SHADOW)
    for x, y, r in ((30, 70, 9), (52, 86, 11), (90, 72, 10), (100, 94, 7), (66, 60, 7), (24, 96, 6)):
        stone(d, x, y, r)
    # one split open, its rings of ice
    x, y, r = 72, 92, 12
    d.pieslice(sc([(x - r, y - r), (x + r, y + r)]), 90, 270, fill=ICE, outline=OL, width=int(1.4 * S))
    d.pieslice(sc([(x - r + 4, y - r), (x + r + 4, y + r)]), 270, 90, fill=ICE, outline=OL, width=int(1.4 * S))
    for k in (0.75, 0.5, 0.25):
        d.arc(sc([(x - r * k, y - r * k), (x + r * k, y + r * k)]), 90, 270, fill=RING, width=int(1.2 * S))
        d.arc(sc([(x + 4 - r * k, y - r * k), (x + 4 + r * k, y + r * k)]), 270, 90, fill=RING, width=int(1.2 * S))
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(11)
    # the shoe the drift banked against
    d.polygon(sc([(70, 50), (100, 50), (110, 62), (108, 70), (70, 70)]), fill=SHOE, outline=OL, width=int(1.8 * S))
    d.rectangle(sc([(70, 44), (84, 52)]), fill=SHOE2, outline=OL, width=int(1.4 * S))
    d.line(sc([(86, 52), (96, 56)]), fill=(210, 190, 150, 255), width=int(1.2 * S))
    heap(d, rnd, 56, 78, 46, 16, 110, 2.6, 4.4)
    return im


save(a(), 'HailDriftA')
save(b(), 'HailDriftB')
save(c(), 'HailDriftC')
print('ok')
