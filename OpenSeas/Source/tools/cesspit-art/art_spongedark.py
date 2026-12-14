# Round 438 of the perfect cesspit: the sponge cathedral's dark (PitPlacesF.cs, the end of SpongesLayout).
#   SpiculeMats A/B/C     on the dark silt, drifts of the glass needles the sponges are built of, left when one dies and
#                         falls apart: fine as straw and criss-crossed like hay, catching what light there is, a few of
#                         the six-rayed stars among them
#   WeddingBaskets A/B/C  on the dark silt, a fallen Venus's flower basket: a curved tube of glass lattice lying on its
#                         side, and inside it, too big now to get out, the pair of pale shrimp that went in young
#   128x128 each, drawn at 4x and brought down.
#   python art_spongedark.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


GL, GLD, GLB = (230, 236, 226, 255), (150, 160, 150, 255), (255, 255, 250, 255)


def star6(d, x, y, r, a):
    for k in range(3):
        b = a + k * math.pi / 3
        d.line(sc([(x - math.cos(b) * r, y - math.sin(b) * r), (x + math.cos(b) * r, y + math.sin(b) * r)]), fill=GL, width=max(1, int(0.7 * S)))
    d.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=GLB)


def spicules(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-6, 6), 64 + rnd.uniform(-6, 6)
    blurred(im, lambda dd: dd.ellipse(sc([(cx - 34, cy - 26), (cx + 34, cy + 26)]), fill=(200, 210, 200, 40)), 8)   # a pale haze of the finest of it
    lay = new(); d = ImageDraw.Draw(lay)
    a0 = rnd.uniform(0, math.pi)
    for _ in range(170):                                     # the needles, mostly lying one way, crossed
        x, y = cx + rnd.gauss(0, 18), cy + rnd.gauss(0, 13)
        if not (10 < x < 118 and 10 < y < 118): continue
        a = a0 + rnd.gauss(0, 0.5) + (math.pi / 2 if rnd.random() < 0.25 else 0)
        L = rnd.uniform(4, 11)
        col = rnd.choice([GL, GLD, (210, 220, 214, 255)])
        d.line(sc([(x - math.cos(a) * L, y - math.sin(a) * L), (x + math.cos(a) * L, y + math.sin(a) * L)]), fill=col[:3] + (rnd.randint(150, 230),), width=max(1, int(0.55 * S)))
    for _ in range(rnd.randint(4, 8)):
        star6(d, cx + rnd.gauss(0, 14), cy + rnd.gauss(0, 10), rnd.uniform(2.2, 3.6), rnd.uniform(0, 1))
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(lay.split()[3].point(lambda v: int(v * 0.5)))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(0.8 * S)), (int(0.6 * S), int(1.0 * S)))
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    for _ in range(rnd.randint(10, 18)):                     # glints
        x, y = cx + rnd.gauss(0, 16), cy + rnd.gauss(0, 12)
        d.ellipse(sc([(x - 0.7, y - 0.7), (x + 0.7, y + 0.7)]), fill=GLB)
    return im


def shrimp(d, x, y, a, s):
    ca, sa = math.cos(a), math.sin(a)
    def T(u, v): return (x + ca * u * s - sa * v * s, y + sa * u * s + ca * v * s)
    body = [T(-5, 0), T(-3, -1.6), T(2, -2), T(5, -1), T(6, 0), T(5, 1.2), T(2, 2), T(-3, 1.4)]
    d.polygon(sc(body), fill=(250, 214, 200, 255), outline=(190, 120, 110, 255))
    for k in range(3): d.line(sc([T(-3 + k * 2.4, -1.6), T(-3 + k * 2.4, 1.6)]), fill=(220, 150, 140, 255), width=max(1, int(0.4 * S)))
    d.line(sc([T(6, -0.4), T(11, -3)]), fill=(220, 150, 140, 255), width=max(1, int(0.4 * S)))
    d.line(sc([T(6, 0.4), T(11, 3)]), fill=(220, 150, 140, 255), width=max(1, int(0.4 * S)))
    d.ellipse(sc([(T(5, -1)[0] - 0.6, T(5, -1)[1] - 0.6), (T(5, -1)[0] + 0.6, T(5, -1)[1] + 0.6)]), fill=(20, 20, 20, 255))


def basket(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-4, 4), 64 + rnd.uniform(-4, 4)
    a = rnd.uniform(-0.5, 0.5) + (math.pi if rnd.random() < 0.5 else 0)
    ca, sa = math.cos(a), math.sin(a)
    L = rnd.uniform(48, 54)
    spine = [(cx + ca * L * t - sa * math.sin(t * 2.2) * 6, cy + sa * L * t + ca * math.sin(t * 2.2) * 6) for t in [k / 20 - 0.5 for k in range(21)]]
    widths = [10 + 6 * math.sin(math.pi * (k / 20) ** 0.8) for k in range(21)]
    top, bot = [], []
    for i in range(21):
        x0, y0 = spine[max(0, i - 1)]; x1, y1 = spine[min(20, i + 1)]
        b = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(b), math.cos(b)
        top.append((spine[i][0] - nx * widths[i], spine[i][1] - ny * widths[i])); bot.append((spine[i][0] + nx * widths[i], spine[i][1] + ny * widths[i]))
    outline = top + bot[::-1]
    blurred(im, lambda dd: dd.polygon(sc([(px + 2, py + 3) for px, py in outline]), fill=(0, 0, 0, 120)), 2)
    d = ImageDraw.Draw(im)
    d.polygon(sc(outline), fill=(200, 214, 206, 70))
    # the two shrimp inside, seen through the lattice
    mid = spine[10]
    shrimp(d, mid[0] - ca * 6, mid[1] - sa * 6, a + 0.3, 1.35)
    shrimp(d, mid[0] + ca * 8, mid[1] + sa * 8 + 1, a + math.pi - 0.2, 1.25)
    lay = new(); dl = ImageDraw.Draw(lay)
    for i in range(0, 21, 2):                                # the rings of the lattice
        dl.line(sc([top[i], bot[i]]), fill=GL[:3] + (220,), width=max(1, int(0.7 * S)))
    for j in range(-3, 4):                                   # the long threads, and the diagonals that make it a basket
        f = j / 3.5
        pts = [(spine[i][0] + (top[i][0] - spine[i][0]) * f, spine[i][1] + (top[i][1] - spine[i][1]) * f) for i in range(21)]
        dl.line(sc(pts), fill=GL[:3] + (200,), width=max(1, int(0.55 * S)))
    for i in range(0, 20, 2):
        dl.line(sc([top[i], bot[i + 2] if i + 2 <= 20 else bot[i]]), fill=GLD[:3] + (170,), width=max(1, int(0.5 * S)))
        dl.line(sc([bot[i], top[i + 2] if i + 2 <= 20 else top[i]]), fill=GLD[:3] + (170,), width=max(1, int(0.5 * S)))
    dl.line(sc(top), fill=GLB, width=max(1, int(1.0 * S))); dl.line(sc(bot), fill=GL, width=max(1, int(1.0 * S)))
    e = spine[-1]; b0 = spine[0]                             # the sieve plate on the open end, the root tuft on the other
    dl.ellipse(sc([(e[0] - widths[-1], e[1] - widths[-1]), (e[0] + widths[-1], e[1] + widths[-1])]), outline=GLB, width=max(1, int(1.0 * S)))
    for k in range(12):
        t = rnd.uniform(0, 2 * math.pi)
        dl.line(sc([b0, (b0[0] - ca * rnd.uniform(6, 14) + math.cos(t) * 4, b0[1] - sa * rnd.uniform(6, 14) + math.sin(t) * 4)]), fill=GL[:3] + (200,), width=max(1, int(0.5 * S)))
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    for _ in range(8):
        i = rnd.randint(0, 20)
        x, y = top[i] if rnd.random() < 0.5 else bot[i]
        d.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=GLB)
    return im


for i, L in enumerate('ABC'):
    save(spicules(4380 + i), 'SpiculeMats', 'SpiculeMats' + L)
    save(basket(4383 + i), 'WeddingBaskets', 'WeddingBaskets' + L)
print('ok')
