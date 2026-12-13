# Round 409 of the perfect cesspit: the kraken's garden, its arm drags and its spat beaks (PitPlacesH.cs, KrakenLayout).
#   ArmDrags A/B/C     out on the open silt, away from the standing arms: where an arm tip dragged across the floor in
#                      the night, a long curling groove ploughed in the silt with its edges heaped up, and the round
#                      prints of the suckers pressed down beside it
#   SquidBeaks A/B/C   on the dark abyss floor: what the kraken coughs up after a meal, as a sperm whale does, the dark
#                      glossy parrot beaks of the squid it ate, a pale pen or two, and a slick of old ink
#   128x128 each, drawn at 4x and brought down.
#   python art_krakendrags.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


BG = (46, 40, 34)


def drag(im, rng, x0, y0, a, L, w):
    # the groove: a curling path, dark at its bed, the silt heaped pale along both lips
    pts = []
    x, y = x0, y0
    turn = rng.choice((-1, 1)) * rng.uniform(0.05, 0.09)
    for k in range(9):
        pts.append((x, y))
        a += turn + rng.uniform(-0.12, 0.12)
        turn *= 1.32
        x += math.cos(a) * L / 8; y += math.sin(a) * L / 8
    P = spline(pts, 8)
    # heaped lips: a soft pale band, wider than the bed
    blurred_on(im, lambda d: d.polygon(sc(ribbon(P, w * 2.2, w * 0.8)), fill=(150, 132, 108, 150)), 1.2, BG)
    # the end where the tip lifted off: the silt pushed up in a little fan
    ex, ey = P[-1]
    blurred_on(im, lambda d: d.ellipse(sc([(ex - w * 1.6, ey - w * 1.6), (ex + w * 1.6, ey + w * 1.6)]), fill=(160, 140, 112, 120)), 1.0, BG)
    blurred_on(im, lambda d: d.polygon(sc(ribbon(P, w * 1.1, w * 0.12)), fill=(22, 18, 16, 200)), 0.6, BG)
    d = ImageDraw.Draw(im)
    # the light catching one lip
    top = ribbon(P, w * 1.5, w * 0.55)[:len(P)]
    d.line(sc(top), fill=(196, 178, 146, 150), width=max(1, int(0.7 * S)))
    # sucker prints along one side, shrinking to the tip
    n = len(P)
    side = 1 if rng.random() < 0.5 else -1
    for i in range(3, n - 3, 6):
        (xa, ya), (xb, yb) = P[i - 1], P[i + 1]
        aa = math.atan2(yb - ya, xb - xa)
        t = i / n
        r = (w * 0.5) * (1 - 0.6 * t) + 0.6
        off = w * 1.1 + r
        cx, cy = P[i][0] - math.sin(aa) * off * side, P[i][1] + math.cos(aa) * off * side
        d.ellipse(sc([(cx - r - 0.5, cy - r - 0.5), (cx + r + 0.5, cy + r + 0.5)]), fill=(140, 122, 98, 150))
        d.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), fill=(30, 25, 22, 190))
        d.ellipse(sc([(cx - r * 0.4, cy - r * 0.4), (cx + r * 0.4, cy + r * 0.4)]), fill=(70, 60, 50, 190))


def drags(variant):
    rng = random.Random(4091 + variant)
    im = new()
    if variant == 0:
        drag(im, rng, 12, 92, -0.5, 110, 5.0)
    elif variant == 1:
        drag(im, rng, 16, 46, 0.3, 92, 4.2); drag(im, rng, 22, 86, -0.35, 80, 3.2)
    else:
        drag(im, rng, 96, 16, 2.0, 104, 4.6)
    return im


BK, BK2, BKH = (34, 24, 20, 255), (78, 52, 38, 255), (168, 130, 96, 255)


def beak(im, rng, x, y, a, L):
    # a squid's beak: a hooked upper jaw like a parrot's, black and glossy at the point and going brown and clear back
    # toward the thin wings the muscle held; the smaller lower jaw tucked under it
    ca, sa = math.cos(a), math.sin(a)
    P = lambda u, v: (x + ca * u * L - sa * v * L, y + sa * u * L + ca * v * L)
    loop = lambda pts: spline([P(u, v) for u, v in pts] + [P(*pts[0])], 6)
    shadow(im, x, y + 1, L * 0.5, L * 0.36, 110)
    # the wings: a faint amber fan
    d = ImageDraw.Draw(im)
    d.polygon(sc(loop([(-0.62, -0.18), (-0.4, -0.42), (-0.08, -0.36), (0.0, -0.05), (-0.2, 0.3), (-0.55, 0.22)])), fill=(150, 104, 62, 150), outline=(90, 60, 40, 200))
    d.polygon(sc(loop([(-0.32, 0.14), (0.05, 0.08), (0.3, 0.12), (0.36, 0.26), (0.08, 0.32), (-0.22, 0.3)])), fill=(70, 46, 32, 255), outline=BK)
    up = [(-0.42, -0.04), (-0.2, -0.32), (0.14, -0.36), (0.42, -0.18), (0.56, 0.14), (0.36, 0.0), (0.1, 0.02), (-0.22, 0.1)]
    d.polygon(sc(loop(up)), fill=BK2, outline=BK)
    # the dark of the point, running back along the hood
    d.polygon(sc(loop([(0.1, -0.33), (0.42, -0.18), (0.56, 0.14), (0.36, 0.0), (0.16, -0.06)])), fill=BK)
    d.line(sc(spline([P(-0.05, -0.27), P(0.25, -0.27), P(0.44, -0.1)], 6)), fill=BKH, width=max(1, int(0.6 * S)))


def pen(im, rng, x, y, a, L):
    # a squid's pen (the gladius): a long clear feather of horn, amber, the rachis down the middle
    ca, sa = math.cos(a), math.sin(a)
    P = lambda u, v: (x + ca * u - sa * v, y + sa * u + ca * v)
    pts = [P(-L / 2 + L * t, (math.sin(math.pi * min(1, t * 1.3)) * L * 0.09)) for t in [k / 12 for k in range(13)]]
    pts2 = [P(-L / 2 + L * t, -(math.sin(math.pi * min(1, t * 1.3)) * L * 0.09)) for t in [k / 12 for k in range(13)]]
    shadow(im, x, y, L * 0.5, L * 0.12, 70)
    d = ImageDraw.Draw(im)
    d.polygon(sc(pts + pts2[::-1]), fill=(214, 184, 126, 170), outline=(120, 92, 56, 220))
    d.line(sc([P(-L / 2, 0), P(L / 2, 0)]), fill=(150, 112, 64, 240), width=max(1, int(0.8 * S)))


def beaks(variant):
    rng = random.Random(4097 + variant)
    im = new()
    # the old ink: a dull slick under the heap
    blurred_on(im, lambda d: d.ellipse(sc([(22, 34), (108, 96)]), fill=(18, 14, 24, 120)), 5, BG)
    if variant != 1:
        pen(im, rng, rng.uniform(52, 76), rng.uniform(48, 80), rng.uniform(0, 6.28), rng.uniform(46, 60))
    if variant == 2:
        pen(im, rng, 70, 58, rng.uniform(0, 6.28), 38)
    n = {0: 5, 1: 3, 2: 7}[variant]
    pts = []
    for _ in range(n):
        for _t in range(40):
            x, y = rng.uniform(30, 98), rng.uniform(32, 96)
            if all((x - a) ** 2 + (y - b) ** 2 > 17 ** 2 for a, b in pts): pts.append((x, y)); break
    pts.sort(key=lambda p: p[1])
    for i, (x, y) in enumerate(pts):
        L = rng.uniform(13, 19) if variant != 1 or i else 26
        beak(im, rng, x, y, rng.uniform(0, 6.28), L)
    return im


for v, L in enumerate('ABC'):
    save(drags(v), 'ArmDrags', 'ArmDrags' + L)
    save(beaks(v), 'SquidBeaks', 'SquidBeaks' + L)
print('done')
