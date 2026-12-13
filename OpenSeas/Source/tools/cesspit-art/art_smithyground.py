# Round 442 of the perfect cesspit: the drowned smithy's yard and fields (PitPlaces24.cs, the end of SmithyLayout).
#   ClinkerHeaps A/B/C  on the paved yard and lane near the smithy, what the smith swept out of the hearths: a heap of
#                       forge clinker, glassy black-brown slag lumps, with the blue-grey flakes of hammer scale scattered
#                       round it and a few bent nails and a spent rasp
#   CastShoes A/B/C     out in the fields, a horseshoe cast by one of the smith's horses on the way in: a worn iron shoe
#                       lying in the grass with two of its nails still in it, rust coming, the hoofprints round it in
#                       the mud and buttercups
#   128x128 each, drawn at 4x and brought down.
#   python art_smithyground.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def lump(d, x, y, r, rnd, cols):
    pts = [(x + math.cos(t) * r * rnd.uniform(0.55, 1.2), y + math.sin(t) * r * 0.8 * rnd.uniform(0.55, 1.2)) for t in [k * math.pi / 7 + rnd.uniform(-0.15, 0.15) for k in range(14)]]
    d.polygon(sc(pts), fill=rnd.choice(cols), outline=(12, 10, 12, 255))
    for _ in range(3):                                       # the pits and bubbles in the slag
        px, py = x + rnd.uniform(-r * 0.5, r * 0.5), y + rnd.uniform(-r * 0.4, r * 0.4)
        d.ellipse(sc([(px - 0.6, py - 0.6), (px + 0.6, py + 0.6)]), fill=(10, 8, 10, 255))
    d.polygon(sc([(x - r * 0.5, y - r * 0.45), (x - r * 0.1, y - r * 0.6), (x + r * 0.05, y - r * 0.35), (x - r * 0.35, y - r * 0.2)]), fill=(110, 120, 150, 190))   # the glassy blue sheen


def clinker(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-6, 6), 64 + rnd.uniform(-6, 6)
    blurred(im, lambda dd: dd.ellipse(sc([(cx - 30, cy - 20), (cx + 30, cy + 22)]), fill=(30, 26, 24, 110)), 6)   # the soot round it
    d = ImageDraw.Draw(im)
    for _ in range(60):                                       # the hammer scale, blue-grey flakes
        x, y = cx + rnd.gauss(0, 18), cy + rnd.gauss(0, 13)
        a = rnd.uniform(0, math.pi); L = rnd.uniform(1, 2.4)
        d.polygon(sc([(x - math.cos(a) * L, y - math.sin(a) * L), (x + math.sin(a) * L * 0.6, y - math.cos(a) * L * 0.6), (x + math.cos(a) * L, y + math.sin(a) * L)]), fill=rnd.choice([(96, 104, 120, 255), (70, 76, 90, 255), (120, 126, 140, 255)]))
    sh = new(); sd = ImageDraw.Draw(sh)
    lumps = sorted([(cy + rnd.gauss(0, 7), cx + rnd.gauss(0, 10), rnd.uniform(3, 7)) for _ in range(16)])
    for y, x, r in lumps: sd.ellipse(sc([(x - r + 1.5, y - r * 0.7 + 2.5), (x + r + 1.5, y + r * 0.7 + 2.5)]), fill=(0, 0, 0, 150))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(1.5 * S)))
    d = ImageDraw.Draw(im)
    for y, x, r in lumps: lump(d, x, y, r, rnd, [(40, 36, 40, 255), (30, 28, 34, 255), (56, 46, 44, 255), (70, 52, 40, 255), (46, 42, 52, 255)])
    for _ in range(rnd.randint(2, 4)):                       # bent nails
        x, y = cx + rnd.gauss(0, 16), cy + rnd.gauss(0, 12); a = rnd.uniform(0, 2 * math.pi)
        d.line(sc([(x, y), (x + math.cos(a) * 5, y + math.sin(a) * 5), (x + math.cos(a + 0.8) * 8, y + math.sin(a + 0.8) * 8)]), fill=(110, 96, 86, 255), width=max(1, int(0.9 * S)))
        d.rectangle(sc([(x - 1, y - 1), (x + 1, y + 1)]), fill=(90, 80, 72, 255))
    if rnd.random() < 0.7:                                   # a spent rasp
        x, y = cx + rnd.uniform(-20, 20), cy + rnd.uniform(10, 18); a = rnd.uniform(-0.4, 0.4)
        ca, sa = math.cos(a), math.sin(a)
        def T(u, v): return (x + ca * u - sa * v, y + sa * u + ca * v)
        d.polygon(sc([T(-14, -2), T(10, -2), T(10, 2), T(-14, 2)]), fill=(120, 124, 130, 255), outline=(50, 52, 56, 255))
        for k in range(-12, 10, 2): d.line(sc([T(k, -2), T(k + 1, 2)]), fill=(80, 84, 90, 255), width=max(1, int(0.5 * S)))
        d.polygon(sc([T(10, -1.2), T(20, -0.8), T(20, 0.8), T(10, 1.2)]), fill=(130, 90, 50, 255), outline=(60, 40, 20, 255))
    return im


def castshoe(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-5, 5), 64 + rnd.uniform(-5, 5)
    blurred(im, lambda dd: dd.ellipse(sc([(cx - 30, cy - 22), (cx + 30, cy + 22)]), fill=(80, 64, 40, 70)), 8)      # the poached mud
    d = ImageDraw.Draw(im)
    for _ in range(rnd.randint(5, 8)):                       # hoofprints: horseshoe-shaped dents
        x, y = cx + rnd.gauss(0, 20), cy + rnd.gauss(0, 14); a = rnd.uniform(0, 2 * math.pi); r = rnd.uniform(5, 6.5)
        d.arc(sc([(x - r, y - r), (x + r, y + r)]), math.degrees(a) + 40, math.degrees(a) + 320, fill=(64, 50, 34, 200), width=int(2.2 * S))
        d.arc(sc([(x - r + 1, y - r + 1.6), (x + r + 1, y + r + 1.6)]), math.degrees(a) + 60, math.degrees(a) + 300, fill=(140, 120, 90, 110), width=int(0.8 * S))
    for _ in range(rnd.randint(3, 6)):                       # buttercups
        x, y = cx + rnd.gauss(0, 22), cy + rnd.gauss(0, 16)
        for k in range(5):
            t = k * 2 * math.pi / 5
            d.ellipse(sc([(x + math.cos(t) * 1.4 - 1.1, y + math.sin(t) * 1.4 - 1.1), (x + math.cos(t) * 1.4 + 1.1, y + math.sin(t) * 1.4 + 1.1)]), fill=(250, 214, 40, 255))
        d.ellipse(sc([(x - 0.6, y - 0.6), (x + 0.6, y + 0.6)]), fill=(200, 150, 20, 255))
    # the shoe
    a = rnd.uniform(0, 2 * math.pi); R, w = 18, 5.6
    sx, sy = cx + rnd.uniform(-4, 4), cy + rnd.uniform(-3, 3)
    outer = [(sx + math.cos(a + t) * R, sy + math.sin(a + t) * R * 0.92) for t in [math.radians(30 + i * 5) for i in range(61)]]
    inner = [(sx + math.cos(a + t) * (R - w), sy + math.sin(a + t) * (R - w) * 0.92) for t in [math.radians(30 + i * 5) for i in range(61)]]
    blurred(im, lambda dd: dd.polygon(sc([(px + 1.4, py + 2.2) for px, py in outer + inner[::-1]]), fill=(0, 0, 0, 150)), 1.4)
    d = ImageDraw.Draw(im)
    d.polygon(sc(outer + inner[::-1]), fill=(96, 92, 92, 255), outline=(30, 28, 28, 255))
    mid = [(sx + math.cos(a + t) * (R - w / 2), sy + math.sin(a + t) * (R - w / 2) * 0.92) for t in [math.radians(30 + i * 5) for i in range(61)]]
    d.line(sc(mid), fill=(70, 66, 66, 255), width=max(1, int(0.8 * S)))                          # the fuller groove
    for i in range(6, 61, 9):                                                                     # the nail holes, two with nails
        x, y = mid[i]
        d.rectangle(sc([(x - 0.7, y - 0.7), (x + 0.7, y + 0.7)]), fill=(30, 28, 28, 255))
    for i in (15, 42):
        x, y = mid[i]
        d.line(sc([(x, y), (x + rnd.uniform(-4, 4), y + rnd.uniform(3, 6))]), fill=(150, 140, 130, 255), width=max(1, int(0.9 * S)))
    for _ in range(6):                                                                            # the rust coming
        i = rnd.randint(0, 60); x, y = mid[i]
        r = rnd.uniform(0.8, 1.8)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(140, 76, 40, 140))
    d.line(sc(outer[10:30]), fill=(170, 166, 160, 255), width=max(1, int(0.7 * S)))               # the worn bright edge
    return im


for i, L in enumerate('ABC'):
    save(clinker(4420 + i), 'ClinkerHeaps', 'ClinkerHeaps' + L)
    save(castshoe(4423 + i), 'CastShoes', 'CastShoes' + L)
print('ok')
