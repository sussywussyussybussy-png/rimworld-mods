# Round 358 of the perfect cesspit: the drowned sky's thistledown drifts (Graphic_Random, 128x128).
#   ThistledownDrift/ThistledownDrift{A,B,C}.png  a long soft drift of thistledown come down out of the sky: white silky
#   parachutes, each a little brown seed with its fan of fine hairs, heaped loose along the wind's line; one thick, one
#   thin and scattered, one with a spent purple thistle head lying in it, still shedding.
#   python art_thistledown.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

ROOT = sys.argv[1]
S = 4
N = 128 * S


def edge_fade(im):
    px = im.load()
    w, h = im.size
    for y in range(h):
        for x in range(w):
            e = min(x, y, w - 1 - x, h - 1 - y)
            if e < 6:
                r, g, b, a = px[x, y]
                px[x, y] = (r, g, b, min(a, int(a * e / 6)))


def pappus(d, rnd, x, y, r):
    # one parachute: the seed, and its fan of silky hairs, more white the more of them overlap
    a0 = rnd.uniform(0, 6.3)
    spread = rnd.uniform(2.2, 6.28)
    n = rnd.randint(16, 26)
    for i in range(n):
        a = a0 + (i / n - 0.5) * spread
        rr = r * rnd.uniform(0.75, 1.0)
        ex, ey = x + math.cos(a) * rr, y + math.sin(a) * rr
        d.line([x * S, y * S, ex * S, ey * S], fill=(252, 252, 248, 150), width=max(1, int(0.4 * S)))
        d.ellipse([(ex - 0.5) * S, (ey - 0.5) * S, (ex + 0.5) * S, (ey + 0.5) * S], fill=(255, 255, 255, 150))
    sx, sy = x - math.cos(a0) * 1.4, y - math.sin(a0) * 1.4
    if rnd.random() < 0.45: d.ellipse([(sx - 0.7) * S, (sy - 0.45) * S, (sx + 0.7) * S, (sy + 0.45) * S], fill=(168, 140, 104, 230))


def make(name, seed, n, L, W, head=False):
    rnd = random.Random(seed)
    im = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    soft = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    ds = ImageDraw.Draw(soft)
    ang = rnd.uniform(-0.4, 0.4)
    c, s_ = math.cos(ang), math.sin(ang)
    cx, cy = 64, 64
    pts = []
    for i in range(n):
        u = rnd.gauss(0, L / 2.4)
        u = max(-L, min(L, u))
        width = W * (1 - (abs(u) / L) ** 2) + 2
        v = rnd.gauss(0, width / 2.2) + math.sin(u / 9) * 3
        pts.append((cx + u * c - v * s_, cy + u * s_ + v * c))
    # the soft white bed of the drift, under the parachutes
    for (x, y) in pts:
        r = rnd.uniform(3, 6)
        ds.ellipse([(x - r) * S, (y - r) * S, (x + r) * S, (y + r) * S], fill=(248, 248, 242, 40))
    im.alpha_composite(soft)
    d = ImageDraw.Draw(im)
    for (x, y) in pts:
        pappus(d, rnd, x, y, rnd.uniform(4.5, 7.5))
    if head:
        # a spent thistle head lying in the drift: the purple tuft gone pale, the green bracts, a bit of stalk
        hx, hy = cx + 6, cy - 2
        d.line([(hx - 6) * S, (hy + 1) * S, (hx - 22) * S, (hy + 9) * S], fill=(64, 80, 44, 255), width=int(2.2 * S))
        for k in range(34):                                       # the tuft, pale purple going to silver at the tips
            a = -0.95 + k * 0.058 + rnd.uniform(-0.03, 0.03)
            L = rnd.uniform(9, 13)
            d.line([(hx + 1) * S, hy * S, (hx + 1 + math.cos(a) * L) * S, (hy + math.sin(a) * L) * S], fill=(186, 132, 196, 255), width=int(1.0 * S))
            d.line([(hx + 1 + math.cos(a) * L * 0.7) * S, (hy + math.sin(a) * L * 0.7) * S, (hx + 1 + math.cos(a) * L) * S, (hy + math.sin(a) * L) * S], fill=(226, 216, 232, 255), width=int(0.8 * S))
        d.ellipse([(hx - 7) * S, (hy - 5.5) * S, (hx + 3) * S, (hy + 5.5) * S], fill=(96, 116, 64, 255), outline=(40, 50, 30, 255), width=S)
        for k in range(9):                                        # the spiny bracts
            a = math.pi * 0.55 + k * 0.32
            bx, by = hx - 2 + math.cos(a) * 4.5, hy + math.sin(a) * 4.5
            tx, ty = hx - 2 + math.cos(a) * 8, hy + math.sin(a) * 7.5
            d.polygon([((bx + math.cos(a + 1.6) * 1.4) * S, (by + math.sin(a + 1.6) * 1.4) * S), (tx * S, ty * S), ((bx - math.cos(a + 1.6) * 1.4) * S, (by - math.sin(a + 1.6) * 1.4) * S)], fill=(120, 140, 80, 255), outline=(40, 50, 30, 255))
        for k in range(8):
            a = rnd.uniform(-1, 1)
            pappus(d, rnd, hx + 10 + math.cos(a) * 3, hy + math.sin(a) * 4, 5.5)
    im = im.resize((128, 128), Image.LANCZOS)
    edge_fade(im)
    os.makedirs(os.path.join(ROOT, 'ThistledownDrift'), exist_ok=True)
    im.save(os.path.join(ROOT, 'ThistledownDrift', name + '.png'))


make('ThistledownDriftA', 1, 120, 46, 14)
make('ThistledownDriftB', 2, 46, 40, 10)
make('ThistledownDriftC', 3, 90, 42, 12, head=True)
print('ok')
