# Round 448 of the perfect cesspit: the drowned hospital's lawns (PitPlaces7.cs, the end of HospitalLayout).
#   BlownSheets A/B/C     round the laundry and its drying green: sheets and pillowcases blown off the lines and lying
#                         crumpled on the grass, white gone grey, the hospital's mark stitched in red in one corner
#   MedicineBottles A/B/C round the isolation pavilion: small bottles thrown out of its window, brown glass and the blue
#                         ribbed poison bottle, a clear one with its cork, one broken in shards
#   LimeLitter A/B/C      on the lawns: what came down off the lime trees, heart-shaped leaves gone yellow and brown,
#                         and the pale winged bracts with their little hard fruits hanging under them
#   (the ballroom's LawnDaisies are scattered on the lawns as they are)
#   128x128 each, drawn at 4x and brought down.
#   python art_hospitalgrounds.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def sheet(im, rng, cx, cy, size, aspect, col, mark):
    # a crumpled rectangle of linen: an irregular outline, then soft fold shadows and highlights across it
    a = rng.uniform(0, 6.28)
    hw, hh = size, size * aspect
    pts = []
    corners = [(-hw, -hh), (hw, -hh), (hw, hh), (-hw, hh)]
    for i in range(4):
        x0, y0 = corners[i]; x1, y1 = corners[(i + 1) % 4]
        for t in (0.0, 0.25, 0.5, 0.75):
            x = x0 + (x1 - x0) * t + rng.uniform(-3, 3); y = y0 + (y1 - y0) * t + rng.uniform(-3, 3)
            if t == 0.0 and rng.random() < 0.5: x *= 0.8; y *= 0.8            # a corner folded under
            pts.append((cx + x * math.cos(a) - y * math.sin(a), cy + x * math.sin(a) + y * math.cos(a)))
    shadow(im, cx, cy, hw * 1.05, hh * 1.05 + 4, 60)
    lay = new(); d = ImageDraw.Draw(lay)
    d.polygon(sc(pts), fill=col, outline=OL)
    mask = lay.split()[3]
    folds = new(); fd = ImageDraw.Draw(folds)
    for k in range(rng.randint(4, 6)):                                        # the folds: a dark crease and a light ridge beside it
        t = rng.uniform(-0.8, 0.8); b = a + rng.uniform(-0.6, 0.6) + (1.57 if rng.random() < 0.5 else 0)
        ox, oy = cx + math.cos(a) * t * hw, cy + math.sin(a) * t * hw
        L = rng.uniform(14, 30)
        p0 = (ox - math.cos(b) * L, oy - math.sin(b) * L); p1 = (ox + math.cos(b) * L, oy + math.sin(b) * L)
        fd.line(sc([p0, p1]), fill=(90, 92, 96, 150), width=int(2.2 * S))
        fd.line(sc([(p0[0] + 2 * math.sin(b), p0[1] - 2 * math.cos(b)), (p1[0] + 2 * math.sin(b), p1[1] - 2 * math.cos(b))]), fill=(255, 255, 255, 110), width=int(2.0 * S))
    folds = folds.filter(ImageFilter.GaussianBlur(1.6 * S))
    folds.putalpha(ImageChops.multiply(folds.split()[3], mask))
    lay.alpha_composite(folds)
    if mark:                                                                  # the laundry mark, in red cross-stitch, in a corner
        mx, my = pts[1]
        mx, my = mx + (cx - mx) * 0.22, my + (cy - my) * 0.22
        for k in range(3):
            x, y = mx + math.cos(a) * k * 2.4, my + math.sin(a) * k * 2.4
            d.line(sc([(x - 0.9, y - 0.9), (x + 0.9, y + 0.9)]), fill=(170, 40, 40, 255), width=max(1, int(0.6 * S)))
            d.line(sc([(x - 0.9, y + 0.9), (x + 0.9, y - 0.9)]), fill=(170, 40, 40, 255), width=max(1, int(0.6 * S)))
    im.alpha_composite(lay)


def sheets(seed):
    rng = random.Random(seed)
    im = new()
    sheet(im, rng, 64 + rng.uniform(-6, 6), 64 + rng.uniform(-6, 6), rng.uniform(30, 36), rng.uniform(0.55, 0.7), (214, 216, 212, 255), True)
    if rng.random() < 0.8:                                                    # a pillowcase blown after it
        sheet(im, rng, 64 + rng.choice([-1, 1]) * rng.uniform(22, 30), 64 + rng.choice([-1, 1]) * rng.uniform(22, 28), rng.uniform(10, 13), 0.66, (200, 206, 210, 255), False)
    return im


def bottle(im, rng, cx, cy, a, L, w, glass, ribbed=False, cork=None, broken=False):
    ca, sa = math.cos(a), math.sin(a)
    def P(u, v): return (cx + ca * u - sa * v, cy + sa * u + ca * v)
    shadow(im, cx + 1, cy + 2, L * 0.55, w * 0.8, 70)
    lay = new(); d = ImageDraw.Draw(lay)
    if broken:                                                                # the neck still whole, the rest in shards round it
        d.polygon(sc([P(L * 0.25, -w * 0.25), P(L * 0.55, -w * 0.22), P(L * 0.55, w * 0.22), P(L * 0.25, w * 0.25), P(L * 0.12, w * 0.4), P(L * 0.18, -w * 0.1)]), fill=glass, outline=OL)
        for k in range(7):
            u, v = rng.uniform(-L * 0.6, L * 0.1), rng.uniform(-w * 1.4, w * 1.4)
            x, y = P(u, v); s = rng.uniform(1.5, 3.5); b = rng.uniform(0, 6.28)
            d.polygon(sc([(x + math.cos(b) * s, y + math.sin(b) * s), (x + math.cos(b + 2.2) * s * 0.7, y + math.sin(b + 2.2) * s * 0.7), (x + math.cos(b + 4.0) * s * 0.9, y + math.sin(b + 4.0) * s * 0.9)]), fill=glass, outline=OL)
    else:
        body = [P(-L * 0.5 + 2, -w / 2), P(L * 0.2, -w / 2), P(L * 0.3, -w * 0.25), P(L * 0.5, -w * 0.22), P(L * 0.5, w * 0.22), P(L * 0.3, w * 0.25), P(L * 0.2, w / 2), P(-L * 0.5 + 2, w / 2), P(-L * 0.5, w * 0.3), P(-L * 0.5, -w * 0.3)]
        d.polygon(sc(body), fill=glass, outline=OL)
        if ribbed:                                                            # the poison bottle's ribs, so it can be known in the dark
            for k in range(5):
                u = -L * 0.4 + k * L * 0.13
                d.line(sc([P(u, -w * 0.42), P(u, w * 0.42)]), fill=tuple(max(0, c - 45) for c in glass[:3]) + (255,), width=max(1, int(0.7 * S)))
        # the light along the glass
        d.line(sc([P(-L * 0.4, -w * 0.25), P(L * 0.15, -w * 0.25)]), fill=(255, 255, 255, 120), width=max(1, int(1.0 * S)))
        if cork is not None:
            d.polygon(sc([P(L * 0.5, -w * 0.2), P(L * 0.5 + 3, -w * 0.2), P(L * 0.5 + 3, w * 0.2), P(L * 0.5, w * 0.2)]), fill=cork, outline=OL)
        else:
            d.line(sc([P(L * 0.5, -w * 0.24), P(L * 0.5, w * 0.24)]), fill=OL, width=max(1, int(0.8 * S)))
        if rng.random() < 0.6 and not ribbed:                                 # a paper label, half washed off
            d.polygon(sc([P(-L * 0.25, -w * 0.5), P(L * 0.05, -w * 0.5), P(L * 0.05, w * 0.5), P(-L * 0.25, w * 0.5)]), fill=(222, 210, 176, 230))
            d.line(sc([P(-L * 0.18, -w * 0.1), P(-L * 0.02, -w * 0.1)]), fill=(90, 70, 60, 255), width=max(1, int(0.5 * S)))
    im.alpha_composite(lay)


def bottles(seed):
    rng = random.Random(seed)
    im = new()
    kinds = [((112, 62, 26, 235), False, (170, 130, 86, 255)), ((40, 70, 150, 235), True, None), ((196, 220, 214, 200), False, (170, 130, 86, 255)), ((112, 62, 26, 235), False, None), ((70, 110, 60, 235), False, None)]
    rng.shuffle(kinds)
    n = rng.randint(3, 4)
    spots = [(44, 50), (84, 46), (60, 82), (88, 84), (40, 86)]
    rng.shuffle(spots)
    for k in range(n):
        glass, ribbed, cork = kinds[k]
        x, y = spots[k]
        bottle(im, rng, x + rng.uniform(-5, 5), y + rng.uniform(-5, 5), rng.uniform(0, 6.28), rng.uniform(22, 30), rng.uniform(8, 10), glass, ribbed, cork, broken=(k == n - 1 and rng.random() < 0.7))
    return im


def leaf(d, rng, cx, cy, s, a, col):
    # a lime leaf: heart-shaped, the stalk out of the notch, the veins fanning
    ca, sa = math.cos(a), math.sin(a)
    def P(u, v): return (cx + ca * u - sa * v, cy + sa * u + ca * v)
    pts = []
    for i in range(24):
        t = i / 24.0 * 6.283
        r = s * (0.75 + 0.25 * math.cos(t)) * (1 - 0.35 * max(0, math.cos(t)) ** 8)
        u, v = math.cos(t) * r, math.sin(t) * r * (0.85 + 0.15 * (1 if math.sin(t) > 0 else 0.9))
        if abs(t - 3.14) < 0.35: u += s * 0.25                                # the notch
        pts.append(P(u, v))
    d.polygon(sc(pts), fill=col, outline=OL)
    dark = tuple(max(0, c - 40) for c in col[:3]) + (255,)
    d.line(sc([P(-s * 0.65, 0), P(s * 0.9, 0)]), fill=dark, width=max(1, int(0.5 * S)))
    for k in (-1, 1):
        for t in (0.0, 0.35):
            d.line(sc([P(-s * 0.3 + t * s, 0), P(t * s + s * 0.1, k * s * 0.6)]), fill=dark, width=max(1, int(0.4 * S)))
    d.line(sc([P(-s * 0.7, 0), P(-s * 1.15, rng.uniform(-2, 2))]), fill=(110, 80, 40, 255), width=max(1, int(0.6 * S)))


def bract(d, rng, cx, cy, s, a):
    # the pale winged bract, and the stalk of little round fruits hanging off its middle
    ca, sa = math.cos(a), math.sin(a)
    def P(u, v): return (cx + ca * u - sa * v, cy + sa * u + ca * v)
    pts = [P(-s, 0), P(-s * 0.6, -s * 0.2), P(s * 0.5, -s * 0.24), P(s, -s * 0.05), P(s * 0.9, s * 0.12), P(-s * 0.6, s * 0.2)]
    d.polygon(sc(pts), fill=(210, 206, 150, 255), outline=OL)
    d.line(sc([P(-s * 0.95, 0), P(s * 0.85, 0)]), fill=(150, 140, 90, 255), width=max(1, int(0.4 * S)))
    mx, my = P(0, 0)
    b = a + rng.choice([-1, 1]) * rng.uniform(0.6, 1.1)
    for k in range(rng.randint(2, 3)):
        e = b + rng.uniform(-0.4, 0.4); L = rng.uniform(5, 8)
        ex, ey = mx + math.cos(e) * L, my + math.sin(e) * L
        d.line(sc([(mx, my), (ex, ey)]), fill=(110, 90, 50, 255), width=max(1, int(0.5 * S)))
        d.ellipse(sc([(ex - 1.6, ey - 1.6), (ex + 1.6, ey + 1.6)]), fill=(140, 120, 70, 255), outline=OL)


def litter(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    cols = [(196, 182, 70, 255), (176, 150, 60, 255), (150, 110, 50, 255), (128, 140, 60, 255), (206, 170, 80, 255)]
    items = []
    for k in range(rng.randint(14, 18)):
        items.append(('L', 64 + rng.gauss(0, 20), 64 + rng.gauss(0, 18)))
    for k in range(rng.randint(3, 5)):
        items.append(('B', 64 + rng.gauss(0, 18), 64 + rng.gauss(0, 16)))
    rng.shuffle(items)
    for kind, x, y in items:
        x = min(112, max(16, x)); y = min(112, max(16, y))
        if kind == 'L': leaf(d, rng, x, y, rng.uniform(6, 8.5), rng.uniform(0, 6.28), rng.choice(cols))
        else: bract(d, rng, x, y, rng.uniform(8, 10), rng.uniform(0, 6.28))
    sh = new(); ImageDraw.Draw(sh)
    alpha = lay.split()[3].filter(ImageFilter.GaussianBlur(1.5 * S))
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(alpha.point(lambda v: v * 60 // 255))
    sh = ImageChops.offset(sh, int(1 * S), int(2 * S))
    im.alpha_composite(sh); im.alpha_composite(lay)
    return im


for n, sd in zip('ABC', (4481, 4482, 4483)):
    save(sheets(sd), 'BlownSheets', 'BlownSheets' + n)
    save(bottles(sd + 10), 'MedicineBottles', 'MedicineBottles' + n)
    save(litter(sd + 20), 'LimeLitter', 'LimeLitter' + n)
print('ok')
