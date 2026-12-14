# Round 426 of the perfect cesspit: the fallen stars' open ground (PitPlacesH.cs, the end of StarfallLayout).
#   IronSpherules A/B/C  on the black grit, beads of meteoric iron that rained out of the fireball as it came down, each
#                        no bigger than a peppercorn: rusty, round, a few still bright where the rust has flaked off
#   ShockedShards A/B/C  on the pale thrown dust, splinters of shocked rock flung out of a crater: angular, grey-blue,
#                        striped across with the fine white lines a shock wave leaves in stone
#   128x128 each, drawn at 4x and brought down.
#   python art_starfallground.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops
ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (28, 26, 24, 255)


def save(im, folder, name):
    os.makedirs(os.path.join(ROOT, folder), exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, folder, name + '.png'))


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (W, W), (0, 0, 0, 0))


def lerp(a, b, t):
    t = max(0.0, min(1.0, t))
    return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(len(a)))


def blurred(im, fn, r):
    lay = new(); fn(ImageDraw.Draw(lay)); im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(r * S)))


def shadow(im, cx, cy, rx, ry, a=110):
    blurred(im, lambda d: d.ellipse(sc([(cx - rx + 2, cy - ry + 3), (cx + rx + 2, cy + ry + 3)]), fill=(30, 26, 18, a)), 2)


def spline(ps, n=10):
    out = []
    P = [ps[0]] + list(ps) + [ps[-1]]
    for i in range(1, len(P) - 2):
        p0, p1, p2, p3 = P[i - 1], P[i], P[i + 1], P[i + 2]
        for k in range(n):
            t = k / n; t2, t3 = t * t, t * t * t
            out.append(tuple(0.5 * ((2 * p1[j]) + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t2 + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t3) for j in (0, 1)))
    out.append(ps[-1])
    return out


def ribbon(pts, w0, w1):
    top, bot = [], []
    n = len(pts)
    for i in range(n):
        x0, y0 = pts[max(0, i - 1)]; x1, y1 = pts[min(n - 1, i + 1)]
        a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
        t = i / max(1, n - 1); w = (w0 + (w1 - w0) * t) / 2
        top.append((pts[i][0] - nx * w, pts[i][1] - ny * w)); bot.append((pts[i][0] + nx * w, pts[i][1] + ny * w))
    return top + bot[::-1]





def blurred_on(im, fn, r, bg):
    lay = Image.new('RGBA', (W, W), bg + (0,)); fn(ImageDraw.Draw(lay)); im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(r * S)))



INK = (30, 24, 24, 255)


def spherules(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-8, 8), 64 + rnd.uniform(-8, 8)
    beads = []
    for _ in range(46):
        a = rnd.uniform(0, 2 * math.pi); r = abs(rnd.gauss(0, 24))
        x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.85
        if 12 < x < 116 and 12 < y < 116: beads.append((x, y, rnd.uniform(1.2, 2.8)))
    blurred(im, lambda d: [d.ellipse(sc([(x - r * 2, y - r * 1.6), (x + r * 2, y + r * 1.6)]), fill=(150, 70, 30, 50)) for x, y, r in beads], 2.5)   # rust bled into the grit
    d = ImageDraw.Draw(im)
    for x, y, r in beads:
        d.ellipse(sc([(x - r + 0.6, y - r + 0.9), (x + r + 0.6, y + r + 0.9)]), fill=(10, 8, 8, 150))
        bright = rnd.random() < 0.2
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(170, 174, 180, 255) if bright else rnd.choice([(150, 72, 34, 255), (124, 58, 28, 255), (176, 96, 44, 255)]))
        d.ellipse(sc([(x - r * 0.6, y - r * 0.7), (x - r * 0.05, y - r * 0.15)]), fill=(250, 250, 255, 230) if bright else (220, 150, 96, 200))
    return im


def shards(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-6, 6), 64 + rnd.uniform(-6, 6)
    out = []
    for _ in range(rnd.randint(6, 9)):
        for t in range(40):
            a = rnd.uniform(0, 2 * math.pi); r = abs(rnd.gauss(0, 24))
            x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.85
            if 22 < x < 106 and 22 < y < 106 and all((x - a2) ** 2 + (y - b2) ** 2 > 220 for a2, b2, _, _ in out):
                out.append((x, y, rnd.uniform(0, math.pi), rnd.uniform(6, 13))); break
    for x, y, a, L in out:
        ca, sa = math.cos(a), math.sin(a)
        w = L * rnd.uniform(0.3, 0.5)
        pts = [(-L, rnd.uniform(-1, 1)), (-L * 0.2, -w), (L * rnd.uniform(0.6, 1.0), -w * 0.4), (L, rnd.uniform(-1, 1)), (L * 0.1, w), (-L * 0.7, w * 0.6)]
        P = [(x + u * ca - v * sa, y + u * sa + v * ca) for u, v in pts]
        shadow(im, x, y, L * 0.9, w * 0.9, 90)
        d = ImageDraw.Draw(im)
        base = rnd.choice([(92, 100, 116), (110, 116, 128), (76, 84, 98)])
        d.polygon(sc(P), fill=base + (255,), outline=(36, 38, 46, 255))
        d.polygon(sc([P[0], P[1], P[2], (x, y)]), fill=tuple(min(255, c + 34) for c in base) + (255,))       # the lit facet
        for k in range(-2, 3):                                                                                 # shock lines
            u0 = k * L * 0.25
            q0 = (x + u0 * ca + w * 0.8 * sa * 0.6, y + u0 * sa - w * 0.8 * ca * 0.6)
            q1 = (x + (u0 + 3) * ca - w * 0.8 * sa * 0.6, y + (u0 + 3) * sa + w * 0.8 * ca * 0.6)
            d.line(sc([q0, q1]), fill=(236, 240, 248, 150), width=max(1, int(0.6 * S)))
    return im


for i, L in enumerate('ABC'):
    save(spherules(4260 + i), 'IronSpherules', 'IronSpherules' + L)
    save(shards(4263 + i), 'ShockedShards', 'ShockedShards' + L)
print('ok')
