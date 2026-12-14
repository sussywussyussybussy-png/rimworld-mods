# Round 372 of the perfect cesspit, the jellyfish bloom: polyp beds. 128x128.
#   PolypBed/PolypBed{A,B,C}.png   where the bloom comes from: a broken shell or a flat stone lying on the pink silt,
#   furred all over with the jellies' polyps, little pale cups each with its ring of threads; some of them grown into
#   stacks of saucers (seen from above, a scalloped rosette in rings), and the topmost saucers peeling off as baby
#   jellies, eight-armed stars of orange-pink, drifting a little way off. A: a shell. B: a stone. C: two shells.
#   python art_polypbed.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OUT = os.path.join(D, 'PolypBed')
os.makedirs(OUT, exist_ok=True)
OL = (90, 60, 66, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    out = np.array(im.resize((128, 128), Image.LANCZOS)).astype(float)
    yy, xx = np.mgrid[0:128, 0:128]
    edge = np.minimum(np.minimum(xx, 127 - xx), np.minimum(yy, 127 - yy))
    out[:, :, 3] *= np.clip(edge / 6.0, 0, 1)
    Image.fromarray(out.astype('uint8'), 'RGBA').save(os.path.join(OUT, name + '.png'))


def blob(cx, cy, rx, ry, rnd, n=18, j=0.18, a0=0.0):
    pts = []
    for k in range(n):
        a = a0 + k / n * 2 * math.pi
        r = 1 + rnd.uniform(-j, j)
        pts.append((cx + math.cos(a) * rx * r, cy + math.sin(a) * ry * r))
    return pts


def inside(poly, x, y):
    c = False
    for i in range(len(poly)):
        x1, y1 = poly[i]; x2, y2 = poly[i - 1]
        if (y1 > y) != (y2 > y) and x < (x2 - x1) * (y - y1) / (y2 - y1 + 1e-9) + x1: c = not c
    return c


def shell(d, cx, cy, rx, ry, rot, rnd):
    # a cockle valve lying hollow side down: an oval with the hinge's beak at the top, ribs running out from it,
    # growth lines across them, and a bite broken out of the rim
    c, s_ = math.cos(rot), math.sin(rot)
    T = lambda x, y: (cx + x * c - y * s_, cy + x * s_ + y * c)
    bite = rnd.uniform(0.2, 1.2)
    pts = []
    for k in range(40):
        a = k / 40 * 2 * math.pi
        r = 1.0
        if abs(((a - bite + math.pi) % (2 * math.pi)) - math.pi) < 0.35: r = 0.82 + rnd.uniform(-0.05, 0.05)
        pts.append(T(math.cos(a) * rx * r, math.sin(a) * ry * r * (0.92 if math.sin(a) < 0 else 1.0)))
    pts.insert(30, T(0, -ry * 1.12))
    d.polygon(sc(pts), fill=(236, 220, 200, 255), outline=OL, width=int(1.4 * S))
    for g in (0.75, 0.5, 0.28):
        oy = ry * (1 - g) * -0.6
        ring = [T(math.cos(k / 30 * 2 * math.pi) * rx * g, oy + math.sin(k / 30 * 2 * math.pi) * ry * g) for k in range(31)]
        d.line(sc(ring), fill=(206, 186, 166, 255), width=int(0.8 * S))
    for k in range(-6, 7):
        a = math.pi / 2 + k * 0.2
        d.line(sc([T(0, -ry * 1.0), T(math.cos(a) * rx * 0.95 * (1 if k else 1), -ry + math.sin(a) * ry * 1.9)]), fill=(214, 192, 170, 255), width=int(0.9 * S))
    d.polygon(sc([T(math.cos(k / 12 * 2 * math.pi) * 3, -ry + math.sin(k / 12 * 2 * math.pi) * 2) for k in range(12)]), fill=(200, 170, 150, 255), outline=OL)
    # keep the ribs inside: redraw the outline
    d.line(sc(pts + [pts[0]]), fill=OL, width=int(1.4 * S))
    return pts


def stone(d, cx, cy, rx, ry, rnd):
    P = blob(cx, cy, rx, ry, rnd, 14, 0.12)
    d.polygon(sc(P), fill=(150, 140, 146, 255), outline=OL, width=int(1.4 * S))
    d.polygon(sc(blob(cx - rx * 0.15, cy - ry * 0.2, rx * 0.6, ry * 0.5, rnd, 12, 0.1)), fill=(172, 162, 168, 255))
    return P


def polyp(d, x, y, r):
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(255, 240, 240, 245), outline=(200, 140, 150, 255), width=max(1, int(0.5 * S)))
    for k in range(8):
        a = k / 8 * 2 * math.pi
        d.line(sc([(x + math.cos(a) * r, y + math.sin(a) * r), (x + math.cos(a) * r * 1.9, y + math.sin(a) * r * 1.9)]), fill=(255, 236, 236, 170), width=max(1, int(0.35 * S)))
    d.ellipse(sc([(x - r * 0.35, y - r * 0.35), (x + r * 0.35, y + r * 0.35)]), fill=(214, 140, 150, 255))


def rosette(d, x, y, r, rings):
    # a strobila from above and a little to one side: a stack of saucers, each a little smaller and set a little
    # higher, with a dark line under each rim, so it reads as a pile
    for i in range(rings):
        rr = r * (1 - i * 0.13)
        oy = -i * 1.3
        pts = []
        for k in range(32):
            a = k / 32 * 2 * math.pi
            q = rr * (1 + 0.07 * math.cos(8 * a))
            pts.append((x + math.cos(a) * q, y + oy + math.sin(a) * q * 0.75))
        d.polygon(sc([(px, py + 1.0) for px, py in pts]), fill=(150, 70, 70, 255))
        d.polygon(sc(pts), fill=(246 - i * 4, 168 + i * 12, 140 + i * 12, 255), outline=(180, 100, 96, 255))
    d.ellipse(sc([(x - r * 0.2, y - rings * 1.3 - r * 0.15), (x + r * 0.2, y - rings * 1.3 + r * 0.15)]), fill=(255, 226, 206, 255))


def ephyra(d, x, y, r, rot, alpha):
    pts = []
    for k in range(16):
        a = rot + k / 16 * 2 * math.pi
        rr = r if k % 2 == 0 else r * 0.45
        pts.append((x + math.cos(a) * rr, y + math.sin(a) * rr))
    d.polygon(sc(pts), fill=(255, 160, 120, alpha), outline=(200, 100, 90, alpha))
    d.ellipse(sc([(x - r * 0.22, y - r * 0.22), (x + r * 0.22, y + r * 0.22)]), fill=(255, 230, 200, alpha))


def furnish(d, polys, rnd, nrose, neph):
    spots = []
    for poly in polys:
        xs = [p[0] for p in poly]; ys = [p[1] for p in poly]
        for _ in range(400):
            x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
            if inside(poly, x, y) and all(math.hypot(x - a, y - b) > 5.0 for a, b in spots): spots.append((x, y))
    rnd.shuffle(spots)
    roses = spots[:nrose]
    for (x, y) in spots[nrose:]: polyp(d, x, y, rnd.uniform(1.6, 2.2))
    for (x, y) in roses: rosette(d, x, y, rnd.uniform(4.6, 5.8), rnd.randint(4, 6))
    for i in range(neph):
        bx, by = roses[i % max(1, len(roses))] if roses else (64, 64)
        a = rnd.uniform(0, 2 * math.pi); dist = rnd.uniform(10, 26)
        ephyra(d, bx + math.cos(a) * dist, by + math.sin(a) * dist, rnd.uniform(4.6, 6.0), rnd.uniform(0, 1), int(255 - dist * 2.5))


def make(name, seed, kind):
    rnd = random.Random(seed)
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    if kind == 'shell':
        polys = [shell(d, 64, 68, 40, 34, rnd.uniform(-0.3, 0.3), rnd)]
    elif kind == 'stone':
        polys = [stone(d, 64, 64, 42, 34, rnd)]
    else:
        polys = [shell(d, 46, 52, 28, 24, -0.6, rnd), shell(d, 82, 84, 25, 21, 0.5, rnd)]
    ImageDraw.Draw(sh).polygon(sc([(x + 2, y + 3) for x, y in polys[0]]), fill=(60, 30, 40, 90))
    base = Image.new('RGBA', im.size, (0, 0, 0, 0))
    base.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    base.alpha_composite(im)
    d = ImageDraw.Draw(base)
    furnish(d, polys, rnd, 3 if kind != 'pair' else 4, 5)
    save(base, name)


make('PolypBedA', 101, 'shell')
make('PolypBedB', 102, 'stone')
make('PolypBedC', 103, 'pair')
print('ok')
