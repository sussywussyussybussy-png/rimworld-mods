# Round 412 of the perfect cesspit: the open eye's capillaries and goosebumps (PitPlacesH.cs, EyeLayout).
#   Capillaries A/B/C   on the white of the eye, away from the iris: fine branching vessels, red going to purple, a
#                       faint flush round them where the eye is tired, finer and finer toward the tips
#   Goosebumps A/B/C    on the wide skin of the lids, away from the rim and the creases: where something walked on it the
#                       skin has come up in goosebumps, each a raised pale bump with a fine dark hair standing up out of
#                       it and its little shadow
#   128x128 each, drawn at 4x and brought down.
#   python art_eyegoose.py "<staged Textures>/OpenSeas/Cesspit/Features"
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

WHITE = (143, 102, 56)
SKIN = (158, 41, 51)


def vessel(d, rng, x, y, a, L, w, depth):
    # a vessel that wanders and branches, thinning
    pts = [(x, y)]
    for k in range(6):
        a += rng.uniform(-0.45, 0.45)
        x += math.cos(a) * L / 6; y += math.sin(a) * L / 6
        pts.append((x, y))
    sp = spline(pts, 5)
    col = (176, 34, 46, 230) if depth == 0 else (150, 40, 70, 210) if depth == 1 else (130, 46, 86, 180)
    for i in range(len(sp) - 1):
        t = i / (len(sp) - 1)
        ww = max(0.5, w * (1 - 0.7 * t))
        d.line(sc([sp[i], sp[i + 1]]), fill=col, width=max(1, int(ww * S)))
    if depth < 2:
        for k in range(rng.randint(2, 3)):
            i = rng.randint(len(sp) // 4, len(sp) - 4)
            (x0, y0), (x1, y1) = sp[i], sp[i + 1]
            aa = math.atan2(y1 - y0, x1 - x0) + rng.choice((-1, 1)) * rng.uniform(0.5, 1.1)
            vessel(d, rng, x0, y0, aa, L * rng.uniform(0.4, 0.6), w * 0.6, depth + 1)


def capillaries(variant):
    rng = random.Random(4121 + variant)
    im = new()
    starts = {0: [(14, 66, 0.1, 86)], 1: [(16, 40, 0.35, 70), (18, 96, -0.3, 64)], 2: [(64, 14, 1.65, 76), (114, 64, 3.3, 58)]}[variant]
    # the faint flush where the eye is tired
    for x, y, a, L in starts:
        mx, my = x + math.cos(a) * L * 0.45, y + math.sin(a) * L * 0.45
        blurred_on(im, lambda dd: dd.ellipse(sc([(mx - L * 0.4, my - L * 0.22), (mx + L * 0.4, my + L * 0.22)]), fill=(190, 60, 60, 70)), 6, WHITE)
    lay = new(); d = ImageDraw.Draw(lay)
    for x, y, a, L in starts:
        vessel(d, rng, x, y, a, L, 2.4, 0)
    # a soft edge on the vessels so they sit in the wet of the eye
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(0.25 * S)))
    # fade out toward the edges of the tile, so no vessel stops at a hard line
    import numpy as np
    a = np.array(im).astype(float)
    yy, xx = np.mgrid[0:W, 0:W] / float(S)
    edge = np.minimum(np.minimum(xx, 128 - xx), np.minimum(yy, 128 - yy))
    a[:, :, 3] *= np.clip(edge / 14.0, 0, 1)
    return Image.fromarray(a.astype('uint8'), 'RGBA')


def bump(im, rng, x, y, r):
    blurred_on(im, lambda d: d.ellipse(sc([(x - r + 0.8, y - r * 0.8 + 1.4), (x + r + 0.8, y + r * 0.8 + 1.4)]), fill=(70, 12, 20, 150)), 0.6, SKIN)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(x - r, y - r * 0.85), (x + r, y + r * 0.85)]), fill=(196, 92, 96, 255))
    d.ellipse(sc([(x - r * 0.6, y - r * 0.7), (x + r * 0.2, y - r * 0.05)]), fill=(226, 140, 140, 255))
    # the fine dark hair standing up out of it, leaning, with a glint
    a = rng.uniform(-2.2, -0.9)
    L = r * rng.uniform(2.0, 3.2)
    tip = (x + math.cos(a) * L, y + math.sin(a) * L)
    mid = (x + math.cos(a) * L * 0.5 + rng.uniform(-0.6, 0.6), y + math.sin(a) * L * 0.5)
    d.line(sc(spline([(x, y - r * 0.2), mid, tip], 4)), fill=(46, 20, 20, 255), width=max(1, int(0.6 * S)))
    # its shadow on the skin
    d.line(sc([(x + 0.4, y + 0.3), (x + L * 0.6, y + L * 0.2)]), fill=(110, 20, 30, 120), width=max(1, int(0.5 * S)))


def goosebumps(variant):
    rng = random.Random(4131 + variant)
    im = new()
    n, R = {0: (20, 40), 1: (13, 30), 2: (26, 48)}[variant]
    cx, cy = 64 + rng.uniform(-6, 6), 64 + rng.uniform(-6, 6)
    pts = []
    for _ in range(n):
        for _t in range(60):
            a = rng.uniform(0, 6.28); rr = R * math.sqrt(rng.uniform(0, 1))
            x, y = cx + math.cos(a) * rr, cy + math.sin(a) * rr * 0.8
            if all((x - u) ** 2 + (y - v) ** 2 > 11 ** 2 for u, v in pts): pts.append((x, y)); break
    pts.sort(key=lambda p: p[1])
    for x, y in pts:
        edge = math.hypot(x - cx, (y - cy) / 0.8) / R
        bump(im, rng, x, y, 3.8 * (1.15 - 0.5 * edge))
    return im


for v, L in enumerate('ABC'):
    save(capillaries(v), 'Capillaries', 'Capillaries' + L)
    save(goosebumps(v), 'Goosebumps', 'Goosebumps' + L)
print('done')
