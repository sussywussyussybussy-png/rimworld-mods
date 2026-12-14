# Round 422 of the perfect cesspit: the brine vents' black silt (PitPlacesG.cs, the end of VentsLayout).
#   VentShrimp A/B/C   a swarm of pale vent shrimp grazing the silt, packed close, each a little curved pinkish-white
#                      body with a bright patch on its back where its eyes should be, all heading roughly one way
#   VentSnow A/B/C     white flakes of bacterial floc settled on the black silt like the first of a snowfall, a few
#                      still drifting down, soft-edged, thicker in the middle
#   128x128 each, drawn at 4x and brought down.
#   python art_ventsilt.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def shrimp(d, x, y, a, L, rnd):
    ca, sa = math.cos(a), math.sin(a)
    P = lambda u, v: (x + u * ca - v * sa, y + u * sa + v * ca)
    body = [P(-L / 2, 0)]
    for k in range(9):
        t = k / 8
        body.append(P(-L / 2 + L * t, -L * 0.22 * math.sin(math.pi * (0.2 + 0.7 * t))))
    for k in range(9):
        t = 1 - k / 8
        body.append(P(-L / 2 + L * t, L * 0.16 * math.sin(math.pi * (0.2 + 0.7 * t))))
    col = lerp((236, 214, 206), (250, 236, 226), rnd.random())
    d.polygon(sc(body), fill=col + (255,), outline=INK)
    for k in range(3):                                                     # the tail segments
        u = -L / 2 + L * (0.16 + k * 0.1)
        d.line(sc([P(u, -L * 0.18), P(u, L * 0.12)]), fill=(196, 170, 164, 255), width=max(1, int(0.4 * S)))
    ex, ey = P(L * 0.2, -L * 0.08)
    d.ellipse(sc([(ex - L * 0.11, ey - L * 0.11), (ex + L * 0.11, ey + L * 0.11)]), fill=(255, 250, 210, 255))       # the bright eye-patch on its back
    d.polygon(sc([P(-L / 2, 0), P(-L / 2 - L * 0.16, -L * 0.1), P(-L / 2 - L * 0.16, L * 0.1)]), fill=col + (255,), outline=INK)
    for s in (-1, 1): d.line(sc([P(L / 2, 0), P(L / 2 + L * 0.3, s * L * 0.12)]), fill=(200, 176, 168, 255), width=max(1, int(0.4 * S)))


def swarm(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-6, 6), 64 + rnd.uniform(-6, 6)
    head = rnd.uniform(0, 2 * math.pi)
    blurred(im, lambda d: d.ellipse(sc([(cx - 34, cy - 26), (cx + 34, cy + 26)]), fill=(200, 160, 150, 40)), 6)
    pts = []
    for _ in range(rnd.randint(24, 32)):
        for _ in range(30):
            a = rnd.uniform(0, 2 * math.pi); r = abs(rnd.gauss(0, 15))
            x, y = cx + math.cos(a) * r * 1.3, cy + math.sin(a) * r
            if 14 < x < 114 and 14 < y < 114 and all((x - p) ** 2 + (y - q) ** 2 > 36 for p, q in pts): break
        pts.append((x, y))
    pts.sort(key=lambda p: p[1])
    d = ImageDraw.Draw(im)
    for x, y in pts:
        shrimp(d, x, y, head + rnd.uniform(-0.5, 0.5), rnd.uniform(10, 13), rnd)
    return im


def snow(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-8, 8), 64 + rnd.uniform(-8, 8)
    flakes = []
    for _ in range(120):
        a = rnd.uniform(0, 2 * math.pi); r = abs(rnd.gauss(0, 30))
        x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.85
        if 10 < x < 118 and 10 < y < 118: flakes.append((x, y, rnd.uniform(1.2, 3.4) * (1.2 - min(1, r / 40)), rnd.randint(150, 240)))
    # a soft drift of it, then the flakes
    blurred(im, lambda d: [d.ellipse(sc([(x - r * 2, y - r * 2), (x + r * 2, y + r * 2)]), fill=(236, 240, 236, 40)) for x, y, r, a in flakes[:40]], 3.0)
    lay = new(); d = ImageDraw.Draw(lay)
    for x, y, r, a in flakes:
        pts = []
        for k in range(7):
            t = k / 7 * 2 * math.pi
            rr = r * rnd.uniform(0.6, 1.2)
            pts.append((x + math.cos(t) * rr, y + math.sin(t) * rr))
        d.polygon(sc(pts), fill=(244, 246, 240, a))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(0.35 * S)))
    d = ImageDraw.Draw(im)
    for _ in range(5):                                                         # a few still coming down: soft streaks
        x, y = cx + rnd.uniform(-30, 30), cy + rnd.uniform(-30, 30)
        if not (14 < x < 114 and 14 < y < 106): continue
        d.line(sc([(x, y), (x + 0.6, y + 6)]), fill=(240, 244, 240, 110), width=int(1.2 * S))
    return im


for i, L in enumerate('ABC'):
    save(swarm(4220 + i), 'VentShrimp', 'VentShrimp' + L)
    save(snow(4223 + i), 'VentSnow', 'VentSnow' + L)
print('ok')
