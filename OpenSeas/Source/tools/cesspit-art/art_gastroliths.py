# Round 301 of the perfect cesspit: the leviathan's gizzard stones, swallowed to grind what it eats and dropped along its
# road polished as glass, three ways (Graphic_Random). 1x1.
#   Gastroliths/GastrolithsA.png  a heap of a dozen, every colour of stone, wet-bright.
#   Gastroliths/GastrolithsB.png  a line of them strung out down a groove, as if they fell one by one as it went.
#   Gastroliths/GastrolithsC.png  one great stone the size of a barrel, polished, the small ones round it.
#   python art_gastroliths.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'Gastroliths')
S = 4
OL = (24, 20, 22, 255)
STONES = [
    ((176, 78, 60, 255), (214, 120, 96, 255)),    # red jasper
    ((222, 216, 204, 255), (250, 248, 240, 255)),  # white quartz
    ((120, 124, 132, 255), (170, 174, 182, 255)),  # grey
    ((196, 150, 90, 255), (232, 196, 140, 255)),   # carnelian-ish
    ((70, 98, 84, 255), (116, 150, 128, 255)),     # green
    ((54, 50, 58, 255), (104, 98, 110, 255)),      # black
]
BAND = (240, 230, 214, 255)
HI = (255, 255, 255, 255)
SHADOW = (0, 0, 0, 60)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def pebble(d, rnd, x, y, rx, ry, col=None, banded=None):
    base, lit = col or rnd.choice(STONES)
    d.ellipse(sc([(x - rx * 0.9, y - ry * 0.1), (x + rx * 1.15, y + ry * 1.2)]), fill=SHADOW)
    d.ellipse(sc([(x - rx, y - ry), (x + rx, y + ry)]), fill=base, outline=OL, width=int(1.2 * S))
    d.ellipse(sc([(x - rx * 0.8, y - ry * 0.8), (x + rx * 0.35, y + ry * 0.3)]), fill=lit)
    if banded if banded is not None else rnd.random() < 0.3:
        for k in range(2):
            o = (k - 0.5) * ry * 0.5
            d.arc(sc([(x - rx * 0.75, y - ry * 0.55 + o), (x + rx * 0.75, y + ry * 0.75 + o)]), 15, 165, fill=BAND, width=int(0.9 * S))
    d.ellipse(sc([(x - rx * 0.55, y - ry * 0.65), (x - rx * 0.2, y - ry * 0.35)]), fill=HI)


def a():
    im, d = new(); rnd = random.Random(51)
    pts = []
    for k in range(40):
        a = rnd.uniform(0, 2 * math.pi); r = math.sqrt(rnd.uniform(0, 1))
        pts.append((64 + math.cos(a) * 38 * r, 66 + math.sin(a) * 28 * r, rnd.uniform(6, 10)))
    keep = []
    for p in sorted(pts, key=lambda q: q[1]):
        if all((p[0] - q[0]) ** 2 + (p[1] - q[1]) ** 2 > (p[2] * 0.9) ** 2 for q in keep): keep.append(p)
    for (x, y, r) in keep[:20]: pebble(d, rnd, x, y, r, r * 0.8)
    return im


def b():
    im, d = new(); rnd = random.Random(52)
    for k in range(8):
        t = k / 7
        x, y = 18 + 92 * t + rnd.uniform(-3, 3), 88 - 50 * t + rnd.uniform(-4, 4)
        r = rnd.uniform(6.5, 10)
        pebble(d, rnd, x, y, r, r * 0.8)
    return im


def c():
    im, d = new(); rnd = random.Random(53)
    for (x, y, r) in ((26, 92, 6), (100, 96, 7), (30, 58, 5)):
        pebble(d, rnd, x, y, r, r * 0.8)
    pebble(d, rnd, 64, 66, 30, 24, col=STONES[0], banded=True)
    for (x, y, r) in ((94, 72, 6), (52, 98, 6), (82, 102, 5)):
        pebble(d, rnd, x, y, r, r * 0.8)
    return im


save(a(), 'GastrolithsA')
save(b(), 'GastrolithsB')
save(c(), 'GastrolithsC')
print('ok')
