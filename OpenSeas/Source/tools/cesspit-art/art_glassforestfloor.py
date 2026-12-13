# Round 460 of the perfect cesspit: the glass forest's floor (PitPlacesG.cs, the end of GlassLayout).
#   GlassLitter A/B/C   under the spires: what they shed, like a wood sheds leaves: thin curved flakes of pale glass,
#                       some clear, some frosted, lying over each other, each with a line of light along its edge
#   StreamGlass A/B/C      along the cold stream: pebbles of glass rolled smooth and frosted by the water, pale green,
#                       white, the odd one blue or brown, in a little drift
#   SpireShoots A/B/C   in the clearings: new spires coming up out of the glass sand, finger-tall, in a clump, clear
#                       at the tips and milky at the root, a ring of disturbed sand round each
#   128x128 each, drawn at 4x and brought down.
#   python art_glassforestfloor.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def drop(lay, im, a=80):
    alpha = lay.split()[3].filter(ImageFilter.GaussianBlur(1.2 * S))
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(alpha.point(lambda v: v * a // 255))
    sh = ImageChops.offset(sh, int(1 * S), int(1.5 * S))
    im.alpha_composite(sh); im.alpha_composite(lay)


EDGE = (60, 70, 78, 255)


def flake(d, rng, x, y, L, a, col):
    # a thin curved flake of glass, like a leaf: two arcs meeting at the ends, a light line along one edge
    ca, sa = math.cos(a), math.sin(a)
    bend = rng.uniform(-0.25, 0.25)
    def P(u, v): return (x + ca * u - sa * (v + bend * (u * u) / L), y + sa * u + ca * (v + bend * (u * u) / L))
    w = L * rng.uniform(0.22, 0.34)
    top = [P(L * (i / 10 - 0.5), w * math.sin(math.pi * i / 10)) for i in range(11)]
    bot = [P(L * (i / 10 - 0.5), -w * 0.6 * math.sin(math.pi * i / 10)) for i in range(11)]
    d.polygon(sc(top + bot[::-1]), fill=col, outline=EDGE)
    d.line(sc(top[2:9]), fill=(250, 254, 255, 235), width=max(1, int(0.7 * S)))


def litter(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    cols = [(220, 232, 236, 200), (200, 220, 228, 170), (236, 242, 244, 220), (190, 214, 220, 150), (214, 228, 222, 190)]
    for k in range(rng.randint(14, 20)):
        a = rng.uniform(0, 6.28); r = rng.uniform(0, 34) ** 1.0
        x, y = 64 + math.cos(a) * r, 64 + math.sin(a) * r * 0.85
        flake(d, rng, x, y, rng.uniform(9, 17), rng.uniform(0, 6.28), rng.choice(cols))
    drop(lay, im, 55)
    return im


def pebbles(seed):
    rng = random.Random(seed)
    im = new()
    def wet(dd):
        for k in range(4):
            x, y = 64 + rng.uniform(-14, 14), 64 + rng.uniform(-10, 10); r = rng.uniform(16, 26)
            dd.ellipse(sc([(x - r, y - r * 0.6), (x + r, y + r * 0.6)]), fill=(60, 70, 80, 60))
    blurred_on(im, wet, 4, (60, 70, 80))
    lay = new(); d = ImageDraw.Draw(lay)
    cols = [(176, 210, 186), (200, 226, 210), (228, 236, 232), (156, 196, 176), (120, 160, 200), (150, 110, 70)]
    weights = [5, 5, 4, 3, 1, 1]
    pool = [c for c, w in zip(cols, weights) for _ in range(w)]
    pts = []
    for k in range(rng.randint(12, 18)):
        a = rng.uniform(0, 6.28); r = rng.uniform(0, 30)
        pts.append((64 + math.cos(a) * r * 1.2, 64 + math.sin(a) * r * 0.7, rng.uniform(2.6, 5.5)))
    pts.sort(key=lambda t: t[1])
    for x, y, s in pts:
        c = rng.choice(pool)
        d.polygon(sc(blob(x, y, s, s * rng.uniform(0.6, 0.85))), fill=c + (235,), outline=tuple(max(0, v - 70) for v in c) + (255,))
        d.ellipse(sc([(x - s * 0.5, y - s * 0.45), (x - s * 0.05, y - s * 0.1)]), fill=(255, 255, 255, 150))     # frosted, a soft shine
    drop(lay, im, 70)
    return im


def blob(cx, cy, rx, ry, n=24):
    return [(cx + math.cos(i * 6.283 / n) * rx, cy + math.sin(i * 6.283 / n) * ry) for i in range(n)]


def shoot(d, x, y, h, w):
    # a little spire seen from above and to the side: a tall thin hexagonal prism, clear at the tip, milky at the root
    pts = [(x - w, y), (x - w * 0.5, y - h), (x + w * 0.5, y - h), (x + w, y)]
    d.polygon(sc([(x - w, y), (x - w * 0.15, y - h * 1.08), (x, y + w * 0.4)]), fill=(206, 222, 228, 220), outline=EDGE)
    d.polygon(sc([(x + w, y), (x - w * 0.15, y - h * 1.08), (x, y + w * 0.4)]), fill=(170, 196, 206, 220), outline=EDGE)
    d.line(sc([(x - w * 0.6, y - h * 0.15), (x - w * 0.2, y - h * 0.9)]), fill=(255, 255, 255, 230), width=max(1, int(0.6 * S)))
    d.ellipse(sc([(x - w * 1.1, y - w * 0.4), (x + w * 1.1, y + w * 0.6)]), fill=(236, 238, 232, 200), outline=EDGE)


def shoots(seed):
    rng = random.Random(seed)
    im = new()
    def ring(dd):
        for k in range(3):
            x, y = 64 + rng.uniform(-10, 10), 70 + rng.uniform(-8, 8); r = rng.uniform(14, 22)
            dd.ellipse(sc([(x - r, y - r * 0.55), (x + r, y + r * 0.55)]), fill=(250, 246, 236, 110))
    blurred_on(im, ring, 3, (250, 246, 236))
    lay = new(); d = ImageDraw.Draw(lay)
    pts = [(64 + rng.uniform(-24, 24), 72 + rng.uniform(-14, 14), rng.uniform(10, 26), rng.uniform(2.2, 3.6)) for k in range(rng.randint(5, 8))]
    pts.sort(key=lambda t: t[1])
    for x, y, h, w in pts: shoot(d, x, y, h, w)
    drop(lay, im, 60)
    return im


for i, L in enumerate('ABC'):
    save(litter(4600 + i), 'GlassLitter', 'GlassLitter' + L)
    save(pebbles(46000 + i), 'StreamGlass', 'StreamGlass' + L)
    save(shoots(460000 + i), 'SpireShoots', 'SpireShoots' + L)
