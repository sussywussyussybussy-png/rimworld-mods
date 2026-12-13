# Round 304 of the perfect cesspit: rushes at the tar pits' lips, rooted where the rain stands in a skin of water over
# the pitch, their feet black with it, three ways (Graphic_Random). 1x1.
#   TarRushes/TarRushesA.png  a clump of rushes and two bulrush heads standing in a puddle of rain on the tar.
#   TarRushes/TarRushesB.png  a clump trodden down on one side, a bird's feather caught black in the pitch at its foot.
#   TarRushes/TarRushesC.png  rushes leaning all one way, the bulrush heads burst to white fluff.
#   python art_tarrushes.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'TarRushes')
S = 4
OL = (20, 18, 16, 255)
TAR, TAR2 = (26, 22, 22, 255), (60, 54, 58, 255)
WATER, WATER2 = (92, 110, 122, 200), (170, 190, 200, 220)
ST, ST2, ST3 = (104, 128, 62, 255), (74, 96, 44, 255), (150, 160, 90, 255)
HEAD, HEAD2 = (110, 70, 40, 255), (150, 100, 62, 255)
FLUFF = (236, 230, 214, 255)
FEATHER = (210, 206, 196, 255)
SHADOW = (0, 0, 0, 60)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def puddle(d, cx, cy, rx, ry):
    d.ellipse(sc([(cx - rx, cy - ry), (cx + rx, cy + ry)]), fill=TAR, outline=OL, width=int(1.2 * S))
    d.ellipse(sc([(cx - rx * 0.8, cy - ry * 0.75), (cx + rx * 0.7, cy + ry * 0.6)]), fill=WATER)
    d.arc(sc([(cx - rx * 0.6, cy - ry * 0.6), (cx + rx * 0.2, cy + ry * 0.2)]), 190, 260, fill=WATER2, width=int(1.4 * S))


def stems(d, rnd, cx, foot, n, h, lean=0.0, spread=16):
    tops = []
    for k in range(n):
        x0 = cx + rnd.uniform(-spread / 2, spread / 2)
        hh = h * rnd.uniform(0.7, 1.05)
        bend = lean * hh + rnd.uniform(-5, 5)
        pts = [(x0, foot), (x0 + bend * 0.3, foot - hh * 0.5), (x0 + bend, foot - hh)]
        d.line(sc(pts), fill=OL, width=int(3 * S), joint='curve')
        d.line(sc(pts), fill=rnd.choice((ST, ST, ST2, ST3)), width=int(1.6 * S), joint='curve')
        # the black of the pitch climbing the foot of each stem
        d.line(sc([(x0, foot), (x0 + bend * 0.06, foot - 5)]), fill=TAR, width=int(2.2 * S))
        tops.append(pts[-1])
    return tops


def blade(d, rnd, cx, foot, a, l):
    x1, y1 = cx + math.cos(a) * l, foot + math.sin(a) * l
    mx, my = cx + math.cos(a) * l * 0.5 + 2, foot + math.sin(a) * l * 0.5
    d.polygon(sc([(cx - 1.5, foot), (mx, my), (x1, y1), (mx + 2.4, my + 1), (cx + 1.5, foot)]), fill=ST, outline=OL, width=int(1 * S))


def bulrush(d, x, y, burst=False):
    d.line(sc([(x, y), (x, y - 6)]), fill=OL, width=int(1.6 * S))
    if burst:
        for k in range(7):
            a = k * 0.9
            d.ellipse(sc([(x - 4 + math.cos(a) * 3, y + 4 + math.sin(a) * 4 - 3), (x + 4 + math.cos(a) * 3, y + 4 + math.sin(a) * 4 + 3)]), fill=FLUFF, outline=(150, 146, 136, 255), width=int(0.6 * S))
        return
    d.rounded_rectangle(sc([(x - 3.2, y), (x + 3.2, y + 14)]), radius=3 * S, fill=HEAD, outline=OL, width=int(1.2 * S))
    d.line(sc([(x - 1.4, y + 2), (x - 1.4, y + 12)]), fill=HEAD2, width=int(1 * S))


def a():
    im, d = new(); rnd = random.Random(71)
    d.ellipse(sc([(22, 92), (110, 118)]), fill=SHADOW)
    puddle(d, 64, 102, 40, 12)
    for k in range(9): blade(d, rnd, 64 + rnd.uniform(-18, 18), 102, -math.pi / 2 + rnd.uniform(-0.9, 0.9), rnd.uniform(26, 40))
    tops = stems(d, rnd, 64, 102, 16, 80, spread=44)
    for (x, y) in tops[:4]: bulrush(d, x, y + 4)
    return im


def b():
    im, d = new(); rnd = random.Random(72)
    d.ellipse(sc([(20, 92), (110, 118)]), fill=SHADOW)
    puddle(d, 60, 104, 36, 11)
    tops = stems(d, rnd, 48, 104, 11, 74, spread=34)
    for (x, y) in tops[:2]: bulrush(d, x, y + 4)
    # the trodden side: stems lying flat
    for k in range(4):
        y = 98 - k * 4
        d.line(sc([(64, 104 - k), (108, y - 6)]), fill=OL, width=int(3 * S))
        d.line(sc([(64, 104 - k), (108, y - 6)]), fill=ST3, width=int(1.6 * S))
    # a feather stuck in the pitch
    d.polygon(sc([(74, 108), (96, 96), (100, 98), (78, 110)]), fill=FEATHER, outline=OL, width=int(1 * S))
    d.line(sc([(70, 111), (98, 97)]), fill=TAR2, width=int(1 * S))
    d.ellipse(sc([(68, 106), (80, 114)]), fill=TAR, outline=OL, width=int(1 * S))
    return im


def c():
    im, d = new(); rnd = random.Random(73)
    d.ellipse(sc([(22, 92), (110, 118)]), fill=SHADOW)
    puddle(d, 58, 104, 34, 10)
    tops = stems(d, rnd, 56, 104, 13, 78, lean=0.35, spread=40)
    for (x, y) in tops[:3]: bulrush(d, x, y + 4, burst=True)
    return im


save(a(), 'TarRushesA')
save(b(), 'TarRushesB')
save(c(), 'TarRushesC')
print('ok')
