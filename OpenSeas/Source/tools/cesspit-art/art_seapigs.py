# Round 362 of the perfect cesspit: the leviathan's road's sea pig herds (Graphic_Random, 128x128).
#   SeaPigHerd/SeaPigHerd{A,B,C}.png  a herd of sea pigs out on the abyss, plump pink see-through sea cucumbers on stubby
#   tube legs, two pairs of feelers up at the front like ears, all facing the same way into the current and grazing the
#   ooze, a trail of their tracks behind them; one big herd, one small, one strung out in a line.
#   python art_seapigs.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw

ROOT = sys.argv[1]
S = 4
N = 128 * S
OL = (110, 50, 70, 255)


def pig(d, rnd, x, y, L, ang):
    c, s_ = math.cos(ang), math.sin(ang)
    W = L * 0.56
    def P(u, v): return ((x + u * c - v * s_) * S, (y + u * s_ + v * c) * S)
    # tracks in the ooze behind it
    for k in range(1, 5):
        for side in (-1, 1):
            px, py = P(-L * 0.5 - k * 2.6, side * W * 0.45)
            d.ellipse([px - 0.7 * S, py - 0.7 * S, px + 0.7 * S, py + 0.7 * S], fill=(90, 80, 74, 90))
    # the legs, stubby, along each side
    for k in range(5):
        u = -L * 0.38 + k * L * 0.19
        for side in (-1, 1):
            a0, b0 = P(u, side * W * 0.45)
            a1, b1 = P(u - 0.6, side * (W * 0.5 + 1.8))
            d.line([a0, b0, a1, b1], fill=(232, 150, 170, 255), width=int(2.0 * S))
    # the body, a soft capsule, see-through pink, darker gut inside
    body = [P(L * 0.5 * math.cos(t), W * 0.5 * math.sin(t) * (1.0 + 0.1 * math.cos(t))) for t in [i / 24 * 2 * math.pi for i in range(24)]]
    d.polygon(body, fill=(246, 178, 196, 225), outline=OL)
    gut = [P(L * 0.3 * math.cos(t) - L * 0.04, W * 0.16 * math.sin(t)) for t in [i / 16 * 2 * math.pi for i in range(16)]]
    d.polygon(gut, fill=(196, 110, 130, 200))
    hx, hy = P(L * 0.12, -W * 0.18)
    d.ellipse([hx - 1.8 * S, hy - 1.0 * S, hx + 1.8 * S, hy + 1.0 * S], fill=(255, 230, 236, 200))      # the shine
    # the feelers at the front, two pairs, up like ears
    for side in (-1, 1):
        for k, (u, l) in enumerate(((0.34, 3.4), (0.24, 2.6))):
            a0, b0 = P(L * u, side * W * 0.2)
            a1, b1 = P(L * u + l * 0.6, side * (W * 0.2 + l))
            d.line([a0, b0, a1, b1], fill=OL, width=int(1.6 * S))
            d.line([a0, b0, a1, b1], fill=(250, 196, 210, 255), width=int(1.0 * S))


def make(name, seed, n, line=False):
    rnd = random.Random(seed)
    im = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    ang = rnd.uniform(-0.5, 0.5) + math.pi * rnd.choice([0, 1])
    pts = []
    for t in range(n * 30):
        if len(pts) >= n: break
        if line:
            k = len(pts)
            u = (k - (n - 1) / 2) * 18
            x, y = 64 + math.cos(ang) * u + rnd.uniform(-4, 4), 64 + math.sin(ang) * u + rnd.uniform(-4, 4)
        else:
            x, y = 64 + rnd.gauss(0, 15), 64 + rnd.gauss(0, 13)
        if not (22 < x < 106 and 22 < y < 106): continue
        if any((x - a) ** 2 + (y - b) ** 2 < 300 for a, b in pts): continue
        pts.append((x, y))
    pts.sort(key=lambda q: q[1])
    for (x, y) in pts:
        pig(d, rnd, x, y, rnd.uniform(15, 19), ang + rnd.uniform(-0.25, 0.25))
    im = im.resize((128, 128), Image.LANCZOS)
    a = np.array(im).astype(float)
    yy, xx = np.mgrid[0:128, 0:128]
    edge = np.minimum(np.minimum(xx, 127 - xx), np.minimum(yy, 127 - yy))
    a[:, :, 3] *= np.clip(edge / 6.0, 0, 1)
    os.makedirs(os.path.join(ROOT, 'SeaPigHerd'), exist_ok=True)
    Image.fromarray(a.astype('uint8'), 'RGBA').save(os.path.join(ROOT, 'SeaPigHerd', name + '.png'))


make('SeaPigHerdA', 1, 6)
make('SeaPigHerdB', 2, 3)
make('SeaPigHerdC', 3, 4, line=True)
print('ok')
