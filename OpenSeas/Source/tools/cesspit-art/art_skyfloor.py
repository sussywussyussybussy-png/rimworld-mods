# Round 430 of the perfect cesspit: the drowned sky's open pale blue (PitPlacesH.cs, the end of DrownedSkyLayout).
#   Gossamer A/B/C     where ballooning spiders came down: loose sheets and skeins of silk so fine it shows only where it
#                      catches the light, shimmering faintly every colour, the little spiders that rode it still on it
#   StormLeaves A/B/C  leaves the storms took up off forests a long way off and let fall here: oak, maple, birch and
#                      beech, red, gold, orange and brown, a twig with two leaves still on it, scattered and curling
#   128x128 each, drawn at 4x and brought down.
#   python art_skyfloor.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def gossamer(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-6, 6), 64 + rnd.uniform(-6, 6)
    silk = new(); sd = ImageDraw.Draw(silk)
    # long loose skeins, drifting curves laid one over another
    for k in range(rnd.randint(34, 46)):
        a = rnd.uniform(-0.5, 0.5) + (k % 3) * 0.6
        x0, y0 = cx + rnd.gauss(0, 18), cy + rnd.gauss(0, 14)
        L = rnd.uniform(24, 56)
        pts = []
        for t in range(7):
            u = -L / 2 + L * t / 6.0
            pts.append((x0 + math.cos(a) * u + math.sin(t * 1.1 + k) * 3, y0 + math.sin(a) * u + math.cos(t * 0.9 + k) * 3))
        pts = spline(pts, 6)
        h = (k * 37) % 360
        col = tuple(min(255, int(238 + 22 * math.cos(math.radians(h + o)))) for o in (0, 120, 240))
        sd.line(sc(pts), fill=col + (210,), width=max(1, int(0.6 * S)))
    # a sheet or two: a faint film where the threads lie thickest
    blurred(im, lambda d: [d.ellipse(sc([(cx - 26 + k * 8, cy - 10 - k * 3), (cx + 6 + k * 8, cy + 12 - k * 3)]), fill=(250, 252, 255, 70)) for k in range(3)], 5)
    im.alpha_composite(silk)
    # the shine along it, where it catches the light
    g = silk.filter(ImageFilter.GaussianBlur(1.6 * S)); g.putalpha(g.split()[3].point(lambda v: min(90, v)))
    im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    # glints where it catches the light: little four-point stars
    for _ in range(rnd.randint(8, 12)):
        x, y = cx + rnd.gauss(0, 16), cy + rnd.gauss(0, 12)
        r = rnd.uniform(1.6, 3.0)
        d.line(sc([(x - r, y), (x + r, y)]), fill=(255, 255, 255, 230), width=max(1, int(0.5 * S)))
        d.line(sc([(x, y - r), (x, y + r)]), fill=(255, 255, 255, 230), width=max(1, int(0.5 * S)))
        d.ellipse(sc([(x - 0.6, y - 0.6), (x + 0.6, y + 0.6)]), fill=(255, 255, 255, 255))
    # the spiders, tiny, dark, a few on the silk
    for _ in range(rnd.randint(4, 7)):
        x, y = cx + rnd.gauss(0, 14), cy + rnd.gauss(0, 10)
        d.ellipse(sc([(x - 1.0, y - 0.8), (x + 1.0, y + 0.8)]), fill=(50, 40, 34, 255))
        d.ellipse(sc([(x + 0.8, y - 0.6), (x + 1.8, y + 0.6)]), fill=(70, 56, 44, 255))
        for k in range(4):
            for s in (-1, 1):
                a = math.radians(-60 + k * 40)
                d.line(sc([(x, y), (x + math.cos(a) * 2.2, y + s * (1.2 + math.sin(a) * 0.4) * 1.6)]), fill=(50, 40, 34, 220), width=max(1, int(0.35 * S)))
    return im


LEAF_COLS = [(196, 60, 36), (226, 128, 40), (236, 186, 52), (150, 92, 44), (178, 40, 40), (210, 160, 70)]


def leaf_shape(kind, L, rnd):
    # the outline of a leaf of each kind, pointing along +x from its stalk at 0
    pts = []
    if kind == 'oak':
        for k in range(21):
            t = k / 20.0
            w = L * 0.32 * math.sin(math.pi * t) ** 0.8 * (0.75 + 0.25 * math.cos(t * 5 * 2 * math.pi))
            pts.append((t * L, -w))
    elif kind == 'maple':
        for k in range(31):
            a = -math.pi + k / 30.0 * math.pi
            lobe = 0.55 + 0.45 * abs(math.cos(a * 2.5)) ** 2
            r = L * 0.5 * lobe
            pts.append((L * 0.45 + math.cos(a + math.pi) * r * -1, math.sin(a) * r))
        return pts + [(p[0], -p[1]) for p in pts[::-1]]
    elif kind == 'birch':
        for k in range(21):
            t = k / 20.0
            w = L * 0.36 * math.sin(math.pi * t ** 0.8) * (1 - t * 0.3)
            if k % 2: w *= 0.92
            pts.append((t * L, -w))
    else:   # beech
        for k in range(21):
            t = k / 20.0
            w = L * 0.3 * math.sin(math.pi * t) ** 0.7
            pts.append((t * L, -w))
    return pts + [(x, -y) for x, y in pts[::-1]]


def leaves(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-6, 6), 64 + rnd.uniform(-6, 6)
    items = []
    for _ in range(rnd.randint(7, 11)):
        for t in range(40):
            a = rnd.uniform(0, 2 * math.pi); r = abs(rnd.gauss(0, 22))
            x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.85
            if 16 < x < 112 and 16 < y < 112 and all((x - a2) ** 2 + (y - b2) ** 2 > 90 for a2, b2 in [(i[0], i[1]) for i in items]):
                items.append((x, y, rnd.uniform(0, 2 * math.pi), rnd.choice(['oak', 'maple', 'birch', 'beech', 'maple']), rnd.uniform(9, 15))); break
    blurred(im, lambda d: [d.ellipse(sc([(x - L * 0.5, y - L * 0.35), (x + L * 0.5, y + L * 0.35)]), fill=(0, 0, 0, 60)) for x, y, a, k, L in items], 2.0)
    d = ImageDraw.Draw(im)
    for x, y, a, kind, L in items:
        col = rnd.choice(LEAF_COLS)
        dark = tuple(int(c * 0.6) for c in col)
        ca, sa = math.cos(a), math.sin(a)
        def P(u, v): return (x + (u - L / 2) * ca - v * sa, y + (u - L / 2) * sa + v * ca)
        shape = [P(u, v) for u, v in leaf_shape(kind, L, rnd)]
        d.polygon(sc(shape), fill=col + (255,), outline=dark + (255,))
        # half of it in shadow, as it curls
        half = [P(u, v) for u, v in leaf_shape(kind, L, rnd) if v >= 0]
        if len(half) > 2: d.polygon(sc(half), fill=tuple(int(c * 0.85) for c in col) + (255,))
        d.line(sc([P(-2, 0), P(L * 0.95, 0)]), fill=dark + (255,), width=max(1, int(0.7 * S)))      # the midrib and stalk
        for k in range(1, 5):
            u = L * k / 5.0
            for s in (-1, 1): d.line(sc([P(u, 0), P(u + L * 0.12, s * L * 0.18)]), fill=dark + (170,), width=max(1, int(0.45 * S)))
    # a twig with two leaves still on it
    if seed % 2 == 0:
        x, y = cx + rnd.uniform(-10, 10), cy + rnd.uniform(-10, 10)
        tw = spline([(x - 18, y + 6), (x - 4, y), (x + 14, y - 4)], 6)
        d.line(sc(tw), fill=(70, 50, 34, 255), width=int(1.6 * S))
        for (tx, ty), s in ((tw[6], -1), (tw[10], 1)):
            pts = [(tx + u * 0.9, ty + s * v) for u, v in leaf_shape('beech', 11, rnd)]
            d.polygon(sc(pts), fill=(236, 186, 52, 255), outline=(140, 110, 30, 255))
    return im


for i, L in enumerate('ABC'):
    save(gossamer(4300 + i), 'Gossamer', 'Gossamer' + L)
    save(leaves(4303 + i), 'StormLeaves', 'StormLeaves' + L)
print('ok')
