# Round 404 of the perfect cesspit: the drowned boatyard's shavings and tar (PitPlaces.cs, BoatyardLayout).
#   WoodShavings A/B/C    out on the yard planking: the curls the planes and adzes took off the boats, drifted
#                         into heaps and scattered thin, with flat adze chips, the odd copper nail, and in one a
#                         chisel somebody put down and never came back for
#   TarSpills A/B/C       near the slipways and the tar pots: black pitch spilled hot and set where it fell, glossy
#                         on top, with drips leading off, a tuft of oakum stuck in it, and a brush stroke where
#                         somebody wiped the brush on the boards
#   128x128 each, drawn at 4x and brought down.
#   python art_boatyardshavings.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


BG = (102, 82, 61)
WOOD = [(222, 190, 136), (208, 172, 118), (196, 158, 104), (230, 204, 156)]


def curl(im, d, cx, cy, r, turns, a0, w, col, rng):
    # a plane shaving: a ribbon wound on itself, wide at the open end, thin at the heart
    pts = []
    n = int(18 * turns) + 4
    for k in range(n):
        t = k / (n - 1)
        a = a0 + t * turns * 2 * math.pi
        rr = r * (1 - 0.75 * t)
        pts.append((cx + math.cos(a) * rr, cy + math.sin(a) * rr * 0.7))
    sh = [(x + 1.2, y + 1.6) for x, y in pts]
    d.polygon(sc(ribbon(sh, w, w * 0.3)), fill=(48, 36, 24, 90))
    d.polygon(sc(ribbon(pts, w, w * 0.3)), fill=col + (255,), outline=lerp(col, (90, 60, 30), 0.55) + (255,))
    dark = lerp(col, (120, 84, 46), 0.5) + (200,)
    for i in range(1, len(pts) - 1, 3):
        x, y = pts[i]
        d.line(sc([(x - 0.5, y), (x + 0.5, y + 0.3)]), fill=dark, width=S)
    # the light along its back
    hi = lerp(col, (255, 245, 220), 0.6) + (210,)
    d.line(sc(pts[:max(3, n // 3)]), fill=hi, width=S)


def chip(d, cx, cy, s, rng, col):
    a = rng.uniform(0, math.pi)
    pts = []
    for k in range(5):
        aa = a + k * 2 * math.pi / 5 + rng.uniform(-0.3, 0.3)
        rr = s * rng.uniform(0.6, 1.1) * (1.6 if k % 2 == 0 else 0.8)
        pts.append((cx + math.cos(aa) * rr, cy + math.sin(aa) * rr * 0.6))
    d.polygon(sc([(x + 1, y + 1.3) for x, y in pts]), fill=(48, 36, 24, 110))
    d.polygon(sc(pts), fill=col + (255,), outline=lerp(col, (80, 55, 30), 0.5) + (255,))
    # grain
    d.line(sc([pts[0], pts[2]]), fill=lerp(col, (130, 92, 52), 0.45) + (200,), width=S)


def nail(d, cx, cy, a):
    dx, dy = math.cos(a) * 3.5, math.sin(a) * 3.5
    d.line(sc([(cx - dx + 0.8, cy - dy + 1), (cx + dx + 0.8, cy + dy + 1)]), fill=(40, 30, 20, 120), width=2 * S)
    d.line(sc([(cx - dx, cy - dy), (cx + dx, cy + dy)]), fill=(70, 130, 105, 255), width=int(1.6 * S))
    d.ellipse(sc([(cx - dx - 1.3, cy - dy - 1.3), (cx - dx + 1.3, cy - dy + 1.3)]), fill=(84, 150, 120, 255), outline=(40, 80, 60, 255))


def shavings(variant):
    rng = random.Random(4040 + variant)
    im = new()
    # a dust of fine sawdust under it all
    def dust(d):
        for _ in range(240):
            r = rng.uniform(0, 44 if variant != 2 else 50); a = rng.uniform(0, 2 * math.pi)
            x, y = 64 + math.cos(a) * r, 66 + math.sin(a) * r * 0.75
            s = rng.uniform(0.6, 1.6)
            d.ellipse(sc([(x - s, y - s), (x + s, y + s)]), fill=rng.choice(WOOD) + (rng.randint(60, 140),))
    blurred_on(im, dust, 0.6, BG)
    d = ImageDraw.Draw(im)
    heaps = {0: [(58, 62, 26, 34)], 1: [(46, 50, 16, 14), (82, 80, 18, 16)], 2: [(64, 64, 44, 26)]}[variant]
    items = []
    for hx, hy, hr, n in heaps:
        for _ in range(n):
            r = hr * math.sqrt(rng.random()); a = rng.uniform(0, 2 * math.pi)
            items.append(('c', hx + math.cos(a) * r, hy + math.sin(a) * r * 0.7))
    for _ in range({0: 9, 1: 7, 2: 14}[variant]):
        items.append(('k', rng.uniform(14, 114), rng.uniform(18, 112)))
    items.sort(key=lambda t: t[2])
    for kind, x, y in items:
        col = rng.choice(WOOD)
        if kind == 'c':
            curl(im, d, x, y, rng.uniform(3.2, 6.5), rng.uniform(1.1, 2.2), rng.uniform(0, 6.28), rng.uniform(2.2, 3.6), col, rng)
        else:
            chip(d, x, y, rng.uniform(2, 3.6), rng, lerp(col, (180, 140, 90), 0.3))
    for _ in range({0: 2, 1: 3, 2: 1}[variant]):
        nail(d, rng.uniform(24, 104), rng.uniform(24, 104), rng.uniform(0, 6.28))
    if variant == 1:
        # the chisel, put down and never picked up again
        x0, y0, x1, y1 = 34, 96, 78, 84
        d.line(sc([(x0 + 1, y0 + 2), (x1 + 1, y1 + 2)]), fill=(30, 22, 14, 120), width=6 * S)
        hx = x0 + (x1 - x0) * 0.55; hy = y0 + (y1 - y0) * 0.55
        d.line(sc([(x0, y0), (hx, hy)]), fill=(132, 84, 46, 255), width=6 * S)        # the handle
        d.line(sc([(x0, y0 - 1.2), (hx, hy - 1.2)]), fill=(176, 120, 70, 255), width=2 * S)
        d.line(sc([(hx, hy), (hx + 3, hy - 0.8)]), fill=(150, 120, 60, 255), width=7 * S)   # the brass ferrule
        d.polygon(sc([(hx + 3, hy - 3), (x1, y1 - 2.4), (x1 + 1.5, y1 + 0.6), (hx + 3, hy + 2.6)]), fill=(96, 104, 108, 255), outline=(40, 44, 48, 255))
        d.line(sc([(hx + 4, hy - 1.6), (x1 - 1, y1 - 1.2)]), fill=(170, 180, 184, 255), width=S)
    return im


def tar(variant):
    rng = random.Random(4140 + variant)
    im = new()
    BLACK = (20, 16, 14)
    def puddle(cx, cy, rx, ry, k=48):
        p1, p2, p3 = rng.uniform(0, 6.28), rng.uniform(0, 6.28), rng.uniform(0, 6.28)
        pts = []
        for i in range(k):
            a = 2 * math.pi * i / k
            rr = 1 + 0.14 * math.sin(2 * a + p1) + 0.1 * math.sin(3 * a + p2) + 0.05 * math.sin(5 * a + p3)
            pts.append((cx + math.cos(a) * rx * rr, cy + math.sin(a) * ry * rr))
        return pts
    blobs = {0: [(60, 62, 26, 18)], 1: [(44, 48, 14, 10), (70, 70, 9, 7), (86, 86, 6, 5), (98, 98, 4, 3)], 2: [(70, 60, 22, 14), (40, 84, 12, 9)]}[variant]
    # a stain soaked into the boards round it
    blurred_on(im, lambda d: [d.polygon(sc(puddle(x, y, rx * 1.35, ry * 1.35)), fill=(46, 34, 24, 150)) for x, y, rx, ry in blobs], 2.2, BG)
    d = ImageDraw.Draw(im)
    # the drips leading off, a dotted run where the pot was carried
    if variant != 1:
        x, y = blobs[0][0] + blobs[0][2] * 0.8, blobs[0][1] + blobs[0][3] * 0.6
        for k in range(7):
            x += rng.uniform(3, 6); y += rng.uniform(2, 5)
            if x > 120 or y > 120: break
            r = rng.uniform(1.0, 2.4) * (1 - k * 0.08)
            d.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=BLACK + (255,))
            d.ellipse(sc([(x - r * 0.4, y - r * 0.6), (x, y - r * 0.2)]), fill=(150, 140, 130, 200))
    for x, y, rx, ry in blobs:
        P = puddle(x, y, rx, ry)
        d.polygon(sc(P), fill=BLACK + (255,), outline=(8, 6, 6, 255))
        # set ripples where it cooled
        for t in (0.72, 0.45):
            d.line(sc(puddle(x - rx * 0.05, y - ry * 0.05, rx * t, ry * t, 14)), fill=(40, 34, 30, 255), width=S)
    # the gloss
    for x, y, rx, ry in blobs:
        blurred(im, lambda dd: dd.ellipse(sc([(x - rx * 0.6, y - ry * 0.75), (x - rx * 0.05, y - ry * 0.35)]), fill=(190, 186, 178, 150)), 0.8)
        d = ImageDraw.Draw(im)
        d.arc(sc([(x - rx * 0.55, y - ry * 0.7), (x - rx * 0.1, y - ry * 0.3)]), 190, 300, fill=(240, 236, 228, 230), width=S)
    if variant in (0, 2):
        # a tuft of oakum stuck in it, the tarred hemp the seams were driven with
        ox, oy = blobs[0][0] + blobs[0][2] * 0.3, blobs[0][1] + blobs[0][3] * 0.15
        for _ in range(36):
            a = rng.uniform(0, 2 * math.pi); l = rng.uniform(3, 9)
            c = rng.choice([(168, 140, 96), (140, 112, 74), (186, 160, 116), (96, 74, 48)])
            mx = ox + math.cos(a) * l * 0.5 + rng.uniform(-1, 1); my = oy + math.sin(a) * l * 0.35
            d.line(sc([(ox, oy), (mx, my), (ox + math.cos(a + 0.3) * l, oy + math.sin(a + 0.3) * l * 0.6)]), fill=c + (255,), width=S, joint='curve')
    if variant == 2:
        # the brush wiped on the boards: a long fading stroke
        y0 = 100
        for k in range(10):
            yy = y0 + k * 0.9
            a = 255 - k * 14
            if rng.random() < 0.75: d.line(sc([(18 + k * 1.5, yy), (60, yy - 4 + rng.uniform(-0.5, 0.5)), (104 - k * 2.5, yy - 2)]), fill=(34, 26, 20, max(50, a - 70)), width=S, joint='curve')
        for x in range(96, 108, 2):
            d.line(sc([(x, y0 - 3), (x + 4, y0 + 10)]), fill=(BG[0] - 10, BG[1] - 10, BG[2] - 10, 180), width=S)
    if variant == 1:
        # the ladle that spilled it, lying in the last of it
        d.line(sc([(26, 30), (46, 44)]), fill=(40, 30, 20, 140), width=4 * S)
        d.line(sc([(24, 28), (44, 42)]), fill=(70, 64, 60, 255), width=3 * S)
        d.ellipse(sc([(40, 38), (54, 50)]), fill=(56, 52, 50, 255), outline=(20, 18, 16, 255))
        d.ellipse(sc([(43, 41), (51, 47)]), fill=BLACK + (255,))
    return im


out = os.path.join(ROOT)
for v, L in enumerate('ABC'):
    save(shavings(v), 'WoodShavings', 'WoodShavings' + L)
    save(tar(v), 'TarSpills', 'TarSpills' + L)
print('done')
