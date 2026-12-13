# Round 293 of the perfect cesspit: hart's-tongue ferns grown on the wishing floor where the wells drip, three ways
# (Graphic_Random). 1x1.
#   WellFern/WellFernA.png  a rosette of long glossy strap leaves, wavy at the edges, coins half hidden under it.
#   WellFern/WellFernB.png  a rosette with one frond turned over to show the brown stripes of its spores beneath.
#   WellFern/WellFernC.png  two young rosettes in a cushion of moss, a coin green with it.
#   python art_wellfern.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'WellFern')
S = 4
OL = (18, 34, 20, 255)
LEAF, LEAF2, LEAF3 = (70, 150, 64, 255), (44, 112, 44, 255), (130, 200, 104, 255)
UNDER, SORI = (120, 164, 96, 255), (140, 90, 46, 255)
MOSS, MOSS2 = (96, 140, 60, 255), (70, 110, 44, 255)
COIN, COIN2, VERD = (222, 182, 80, 255), (178, 138, 52, 255), (110, 160, 130, 255)
SHADOW = (20, 30, 20, 60)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def frond(d, x, y, a, l, w, under=False):
    ca, sa = math.cos(a), math.sin(a)
    px, py = -sa, ca
    left, right = [], []
    for k in range(13):
        t = k / 12
        ww = w * math.sin(math.pi * min(1, t * 1.15)) ** 0.6 * (1 + 0.12 * math.sin(t * 40))
        cx, cy = x + ca * l * t, y + sa * l * t
        left.append((cx + px * ww, cy + py * ww)); right.append((cx - px * ww, cy - py * ww))
    pts = left + right[::-1]
    d.polygon(sc(pts), fill=UNDER if under else LEAF, outline=OL, width=int(1.3 * S))
    d.line(sc([(x, y), (x + ca * l * 0.95, y + sa * l * 0.95)]), fill=LEAF2, width=int(1.2 * S))
    if under:
        for k in range(2, 11):
            t = k / 12
            cx, cy = x + ca * l * t, y + sa * l * t
            for s in (-1, 1):
                d.line(sc([(cx + px * s * 1.2, cy + py * s * 1.2), (cx + px * s * w * 0.6 + ca * 2, cy + py * s * w * 0.6 + sa * 2)]), fill=SORI, width=int(1.4 * S))
    else:
        d.line(sc([(x + ca * l * 0.2 + px * w * 0.35, y + sa * l * 0.2 + py * w * 0.35), (x + ca * l * 0.7 + px * w * 0.35, y + sa * l * 0.7 + py * w * 0.35)]), fill=LEAF3, width=int(1.2 * S))


def coin(d, x, y, r=4.4, green=False):
    d.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=VERD if green else COIN, outline=OL, width=int(1 * S))
    d.ellipse(sc([(x - r * 0.55, y - r * 0.45), (x + r * 0.55, y + r * 0.45)]), outline=COIN2 if not green else MOSS2, width=int(0.8 * S))


def rosette(d, rnd, x, y, n, l, w, under_k=-1):
    d.ellipse(sc([(x - l * 0.9, y - l * 0.5), (x + l * 0.9, y + l * 0.8)]), fill=SHADOW)
    angs = sorted([k * 2 * math.pi / n + rnd.uniform(-0.25, 0.25) for k in range(n)], key=lambda a: math.sin(a))
    for i, a in enumerate(angs):
        frond(d, x, y, a, l * rnd.uniform(0.8, 1.05), w, under=(i == under_k))


def a():
    im, d = new()
    coin(d, 30, 98); coin(d, 96, 104); coin(d, 104, 40)
    rosette(d, random.Random(1), 64, 64, 9, 46, 7)
    return im


def b():
    im, d = new()
    coin(d, 22, 40)
    rosette(d, random.Random(2), 64, 66, 8, 44, 7, under_k=7)
    return im


def c():
    im, d = new()
    rnd = random.Random(3)
    for k in range(70):
        x, y, r = rnd.uniform(24, 104), rnd.uniform(40, 100), rnd.uniform(2, 4)
        if ((x - 64) / 42) ** 2 + ((y - 70) / 30) ** 2 > 1: continue
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=MOSS if k % 2 else MOSS2)
    coin(d, 84, 90, green=True)
    rosette(d, rnd, 46, 62, 6, 26, 5)
    rosette(d, rnd, 84, 66, 5, 22, 4.6)
    return im


save(a(), 'WellFernA')
save(b(), 'WellFernB')
save(c(), 'WellFernC')
print('ok')
