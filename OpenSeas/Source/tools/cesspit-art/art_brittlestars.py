# Round 361 of the perfect cesspit: the sponge cathedral's brittle star beds (Graphic_Random, 128x128).
#   BrittleStarBed/BrittleStarBed{A,B,C}.png  a bed of brittle stars on the dark silt outside the cathedral, packed disc to
#   disc, each a little round body and five long thin snaking arms, some arms lifted into the current to catch what
#   drifts past: pale grey, orange, a few banded; one thick bed, one thin, one round a broken bit of glass sponge.
#   python art_brittlestars.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw

ROOT = sys.argv[1]
S = 4
N = 128 * S
COLS = [(214, 206, 196), (226, 150, 96), (200, 120, 110), (236, 226, 210), (170, 160, 170)]
OL = (40, 30, 30, 255)


def star(d, rnd, x, y, r, col, current):
    band = rnd.random() < 0.25
    a0 = rnd.uniform(0, 6.3)
    lifted = [rnd.random() < 0.3 for i in range(5)]
    for i in range(5):
        a = a0 + i * 2 * math.pi / 5
        L = r * rnd.uniform(3.6, 4.8)
        pts = []
        w = rnd.uniform(0.8, 1.2)
        for k in range(9):
            t = k / 8
            aa = a + math.sin(t * 3 + i * 1.7) * 0.28 * t
            if lifted[i]: aa += ((current - a + math.pi) % (2 * math.pi) - math.pi) * t * 0.45   # an arm up in the current, leaning its way
            pts.append((x + math.cos(aa) * L * t, y + math.sin(aa) * L * t))
        sp = [(px * S, py * S) for px, py in pts]
        c = tuple(min(255, v + (30 if lifted[i] else 0)) for v in col) + (255,)
        d.line(sp, fill=OL, width=int((w + 0.9) * S), joint='curve')
        d.line(sp, fill=c, width=int(w * S), joint='curve')
        if band:
            for k in range(2, 8, 2):
                px, py = pts[k]
                d.ellipse([(px - 0.6) * S, (py - 0.6) * S, (px + 0.6) * S, (py + 0.6) * S], fill=(90, 60, 60, 255))
    d.ellipse([(x - r) * S, (y - r) * S, (x + r) * S, (y + r) * S], fill=col + (255,), outline=OL, width=S)
    for i in range(5):                                     # the five-lobed pattern on the disc
        a = a0 + (i + 0.5) * 2 * math.pi / 5
        d.ellipse([(x + math.cos(a) * r * 0.5 - r * 0.25) * S, (y + math.sin(a) * r * 0.5 - r * 0.25) * S,
                   (x + math.cos(a) * r * 0.5 + r * 0.25) * S, (y + math.sin(a) * r * 0.5 + r * 0.25) * S], fill=tuple(max(0, v - 25) for v in col) + (255,))


def make(name, seed, n, spread, sponge=False):
    rnd = random.Random(seed)
    im = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    current = rnd.uniform(-2.6, -2.0)
    if sponge:
        # a broken length of glass sponge lying on the silt, its lattice pale and see-through
        x0, y0, x1, y1 = 40, 76, 86, 58
        d.line([x0 * S, y0 * S, x1 * S, y1 * S], fill=(230, 236, 230, 150), width=int(11 * S))
        for k in range(12):
            t = k / 11
            px, py = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
            d.line([(px - 3) * S, (py - 5) * S, (px + 3) * S, (py + 5) * S], fill=(250, 252, 248, 200), width=S)
            d.line([(px + 3) * S, (py - 5) * S, (px - 3) * S, (py + 5) * S], fill=(250, 252, 248, 200), width=S)
    pts = []
    for i in range(n * 6):
        if len(pts) >= n: break
        x, y = 64 + rnd.gauss(0, spread), 64 + rnd.gauss(0, spread * 0.8)
        if not (18 < x < 110 and 18 < y < 110): continue
        if any((x - a) ** 2 + (y - b) ** 2 < 64 for a, b in pts): continue
        pts.append((x, y))
    for (x, y) in pts:
        star(d, rnd, x, y, rnd.uniform(1.8, 2.5), rnd.choice(COLS), current)
    im = im.resize((128, 128), Image.LANCZOS)
    a = np.array(im).astype(float)
    yy, xx = np.mgrid[0:128, 0:128]
    edge = np.minimum(np.minimum(xx, 127 - xx), np.minimum(yy, 127 - yy))
    a[:, :, 3] *= np.clip(edge / 6.0, 0, 1)
    os.makedirs(os.path.join(ROOT, 'BrittleStarBed'), exist_ok=True)
    Image.fromarray(a.astype('uint8'), 'RGBA').save(os.path.join(ROOT, 'BrittleStarBed', name + '.png'))


make('BrittleStarBedA', 1, 26, 18)
make('BrittleStarBedB', 2, 12, 16)
make('BrittleStarBedC', 3, 18, 18, sponge=True)
print('ok')
