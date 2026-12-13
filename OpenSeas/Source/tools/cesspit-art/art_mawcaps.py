# Round 408 of the perfect cesspit: the black maw's shed tooth caps and breath pores (PitPlacesH.cs, MawLayout).
#   ShedToothCaps A/B/C   in the lanes beside the rows: the hollow horn caps the teeth shed as the new ones push up
#                         under them, like a lamprey's, lying where they fell, pale and ridged, some whole, some split,
#                         one still sharp enough to cut
#   BreathPores A/B/C     out in the open lanes between the rows: pores in the black floor that breathe, a ring of
#                         dull pink, puckered tissue round each dark mouth, the warm water shimmering up out of it
#                         with a string of bubbles
#   128x128 each, drawn at 4x and brought down.
#   python art_mawcaps.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


BG = (24, 22, 26)
IV, IV2, IV3 = (232, 220, 190), (196, 180, 146), (140, 124, 96)


def cap(im, x, y, a, L, rng, split=False):
    # a hollow cone of horn lying on its side: the open base a dark ellipse, ridges round it, the tip curving
    ca, sa = math.cos(a), math.sin(a)
    P = lambda u, v: (x + ca * u - sa * v, y + sa * u + ca * v)
    W0 = L * 0.42
    curve = rng.uniform(-0.25, 0.25)
    side1 = [P(-L / 2 + t * L, -W0 / 2 * (1 - t) ** 0.9 + curve * L * t * t) for t in [k / 10 for k in range(11)]]
    side2 = [P(-L / 2 + t * L, W0 / 2 * (1 - t) ** 0.9 + curve * L * t * t) for t in [k / 10 for k in range(11)]]
    poly = side1 + side2[::-1]
    shadow(im, x, y + 1, L * 0.5, W0 * 0.5, 120)
    d = ImageDraw.Draw(im)
    d.polygon(sc(poly), fill=IV, outline=(70, 60, 46, 255))
    # the shade along one side
    d.polygon(sc(side2[:9] + [P(-L / 2 + t * L, W0 / 4 * (1 - t) + curve * L * t * t) for t in [k / 10 for k in range(8, -1, -1)]]), fill=IV2)
    # growth ridges round it
    for k in range(1, 6):
        t = k / 7
        d.line(sc([side1[int(t * 10)], side2[int(t * 10)]]), fill=IV3, width=max(1, int(0.6 * S)))
    # the open base: a dark ellipse
    bx, by = P(-L / 2, 0)
    rr = W0 / 2
    d.ellipse(sc([(bx - rr * 0.5, by - rr), (bx + rr * 0.5, by + rr)]), fill=(40, 30, 26, 255), outline=(70, 60, 46, 255))
    if split:
        d.line(sc([P(-L / 2, -W0 * 0.1), P(L * 0.1, 0), P(L * 0.3, W0 * 0.05)]), fill=(50, 40, 30, 255), width=max(1, int(0.8 * S)))
    tx, ty = P(L / 2, curve * L)
    d.ellipse(sc([(tx - 0.6, ty - 0.6), (tx + 0.6, ty + 0.6)]), fill=(255, 250, 236, 255))


def caps(variant):
    rng = random.Random(4081 + variant)
    im = new()
    n = {0: 5, 1: 3, 2: 7}[variant]
    pts = []
    for _ in range(n):
        for _t in range(30):
            x, y = rng.uniform(26, 102), rng.uniform(26, 102)
            if all((x - a) ** 2 + (y - b) ** 2 > 20 ** 2 for a, b in pts): pts.append((x, y)); break
    pts.sort(key=lambda p: p[1])
    for i, (x, y) in enumerate(pts):
        L = rng.uniform(14, 22) if variant != 1 or i else 30
        cap(im, x, y, rng.uniform(0, 6.28), L, rng, split=rng.random() < 0.3)
    return im


def pores(variant):
    rng = random.Random(4091 + variant)
    im = new()
    n = {0: 1, 1: 2, 2: 3}[variant]
    spots = [(64, 64, 18)] if n == 1 else [(50, 58, 14), (84, 80, 11)] if n == 2 else [(44, 48, 11), (82, 56, 13), (60, 90, 9)]
    for x, y, r in spots:
        # the warm glow of the breath, dull rose, soft on the black
        blurred_on(im, lambda d: d.ellipse(sc([(x - r * 1.9, y - r * 1.6), (x + r * 1.9, y + r * 1.6)]), fill=(120, 50, 60, 90)), 3.0, BG)
        d = ImageDraw.Draw(im)
        # puckered tissue: wedges round the mouth
        k = 14
        pts = []
        for i in range(k * 2):
            a = math.pi * i / k
            rr = r * (1.05 if i % 2 == 0 else 0.82) * rng.uniform(0.95, 1.05)
            pts.append((x + math.cos(a) * rr, y + math.sin(a) * rr * 0.85))
        d.polygon(sc(pts), fill=(150, 80, 86, 255), outline=(60, 26, 32, 255))
        for i in range(0, k * 2, 2):
            a = math.pi * i / k
            d.line(sc([(x + math.cos(a) * r * 0.45, y + math.sin(a) * r * 0.38), (x + math.cos(a) * r * 1.0, y + math.sin(a) * r * 0.85)]), fill=(104, 46, 54, 255), width=max(1, int(0.7 * S)))
        d.ellipse(sc([(x - r * 0.55, y - r * 0.47), (x + r * 0.55, y + r * 0.47)]), fill=(186, 112, 116, 255), outline=(70, 30, 36, 255))
        d.ellipse(sc([(x - r * 0.36, y - r * 0.3), (x + r * 0.36, y + r * 0.3)]), fill=(14, 8, 10, 255))
        # the shimmer of warm water going up: wavy pale lines above, and bubbles
        for j in range(3):
            xs = x + (j - 1) * r * 0.3
            line = [(xs + math.sin(t * 0.9 + j) * 1.4, y - r * 0.4 - t * 2.2) for t in range(8)]
            d.line(sc(line), fill=(230, 190, 190, 90), width=max(1, int(0.6 * S)))
        for b in range(rng.randint(2, 4)):
            bx = x + rng.uniform(-r * 0.3, r * 0.3); by = y - r * 0.5 - b * rng.uniform(3, 5); br = rng.uniform(0.9, 1.8)
            d.ellipse(sc([(bx - br, by - br), (bx + br, by + br)]), outline=(240, 220, 220, 220), width=max(1, int(0.5 * S)))
    return im


for v, L in enumerate('ABC'):
    save(caps(v), 'ShedToothCaps', 'ShedToothCaps' + L)
    save(pores(v), 'BreathPores', 'BreathPores' + L)
print('done')
