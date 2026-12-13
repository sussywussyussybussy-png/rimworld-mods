# Round 406 of the perfect cesspit: the drowned menagerie's crowd litter and elephant tracks (PitPlaces2.cs,
# MenagerieLayout).
#   PeanutShells A/B/C     between the benches and the cages, where the crowd stood to look: the shells of the
#                          peanuts they bought to throw to the elephant, split and trodden, a twist of red-striped
#                          paper bag, a torn ticket stub
#   ElephantTracks A/B/C   out on the common round the cages: the great round prints of the elephant walked from the
#                          tethering line to the ring and back, pressed into the sawdust, the marks of its toenails
#                          along the front of each, a wisp of straw carried along
#   128x128 each, drawn at 4x and brought down.
#   python art_menagerietracks.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


BG = (110, 88, 58)
SHELL, SHELL2 = (206, 170, 116), (168, 128, 80)


def shell(d, x, y, a, s, rng):
    # a split peanut half: a waisted pod, waffled, hollow side up or down
    ca, sa = math.cos(a), math.sin(a)
    P = lambda u, v: (x + ca * u - sa * v, y + sa * u + ca * v)
    pts = []
    for k in range(24):
        t = k / 24 * 2 * math.pi
        u = math.cos(t) * s * 1.6
        w = math.sin(t) * s * (0.95 - 0.25 * math.cos(2 * t))
        pts.append(P(u, w))
    d.polygon(sc([(px + 0.8, py + 1.1) for px, py in pts]), fill=(54, 40, 24, 110))
    hollow = rng.random() < 0.5
    d.polygon(sc(pts), fill=(232, 210, 170, 255) if hollow else SHELL, outline=(100, 70, 40, 255))
    if hollow:
        d.polygon(sc([P(math.cos(k / 16 * 6.28) * s * 1.3, math.sin(k / 16 * 6.28) * s * 0.4) for k in range(16)]), fill=SHELL2)
    else:
        for k in (-1, 0, 1):
            d.line(sc([P(k * s * 0.6, -s * 0.5), P(k * s * 0.6, s * 0.5)]), fill=SHELL2, width=max(1, int(0.6 * S)))
        d.line(sc([P(-s * 1.4, 0), P(s * 1.4, 0)]), fill=SHELL2, width=max(1, int(0.6 * S)))


def litter(variant):
    rng = random.Random(4061 + variant)
    im = new()
    blurred_on(im, lambda d: [d.ellipse(sc([(x - 3, y - 2), (x + 3, y + 2)]), fill=(90, 70, 44, 120)) for x, y in [(rng.uniform(20, 108), rng.uniform(20, 108)) for _ in range(14)]], 2, BG)
    d = ImageDraw.Draw(im)
    if variant in (0, 2):
        # the paper bag, twisted shut at the neck, red stripes, trodden flat
        bx, by = (40, 76) if variant == 0 else (82, 44)
        bag = [(bx - 10, by - 8), (bx + 8, by - 10), (bx + 12, by + 8), (bx - 8, by + 12)]
        d.polygon(sc([(px + 1, py + 1.5) for px, py in bag]), fill=(54, 40, 24, 110))
        d.polygon(sc(bag), fill=(236, 228, 206, 255), outline=(110, 90, 66, 255))
        for k in range(4):
            t = (k + 0.5) / 4
            x0 = bag[0][0] + (bag[1][0] - bag[0][0]) * t; y0 = bag[0][1] + (bag[1][1] - bag[0][1]) * t
            x1 = bag[3][0] + (bag[2][0] - bag[3][0]) * t; y1 = bag[3][1] + (bag[2][1] - bag[3][1]) * t
            d.line(sc([(x0, y0), (x1, y1)]), fill=(196, 52, 44, 255), width=int(1.6 * S))
        d.polygon(sc([(bx + 10, by - 2), (bx + 18, by - 6), (bx + 19, by + 2), (bx + 12, by + 4)]), fill=(222, 212, 188, 255), outline=(110, 90, 66, 255))
    if variant in (1, 2):
        # a torn ticket stub
        tx, ty = (70, 84) if variant == 1 else (34, 92)
        tk = [(tx - 9, ty - 4), (tx + 9, ty - 6), (tx + 10, ty + 2), (tx + 7, ty + 3), (tx + 8, ty + 5), (tx - 8, ty + 6)]
        d.polygon(sc(tk), fill=(236, 150, 90, 255), outline=(120, 70, 40, 255))
        d.line(sc([(tx - 6, ty - 1), (tx + 4, ty - 2)]), fill=(140, 70, 40, 255), width=int(0.8 * S))
        d.line(sc([(tx - 6, ty + 2), (tx + 1, ty + 1.5)]), fill=(140, 70, 40, 255), width=int(0.8 * S))
    n = {0: 16, 1: 22, 2: 12}[variant]
    for _ in range(n):
        r = 46 * math.sqrt(rng.random()); a = rng.uniform(0, 6.28)
        shell(d, 64 + math.cos(a) * r, 64 + math.sin(a) * r * 0.85, rng.uniform(0, 6.28), rng.uniform(3.4, 4.4), rng)
    # a whole nut or two, the red-skinned kernels
    for _ in range(3):
        x, y = rng.uniform(26, 102), rng.uniform(26, 102)
        d.ellipse(sc([(x - 1.8, y - 1.3), (x + 1.8, y + 1.3)]), fill=(170, 80, 56, 255), outline=(90, 40, 28, 255))
    return im


def print_at(im, x, y, a, r, rng):
    # one great round print: the pressed hollow, a raised rim of sawdust round it, the toenail marks at the front
    ca, sa = math.cos(a), math.sin(a)
    blurred_on(im, lambda d: d.ellipse(sc([(x - r * 1.15, y - r * 1.05), (x + r * 1.15, y + r * 1.05)]), fill=(160, 134, 92, 160)), 1.2, BG)
    blurred_on(im, lambda d: d.ellipse(sc([(x - r, y - r * 0.92), (x + r, y + r * 0.92)]), fill=(70, 54, 34, 210)), 0.8, BG)
    d = ImageDraw.Draw(im)
    # the cracked pad pattern in the bottom of it
    for _ in range(7):
        u, v = rng.uniform(-r * 0.6, r * 0.6), rng.uniform(-r * 0.6, r * 0.6)
        d.line(sc([(x + u, y + v), (x + u + rng.uniform(-4, 4), y + v + rng.uniform(-4, 4))]), fill=(56, 42, 26, 200), width=max(1, int(0.6 * S)))
    for k in range(-2, 3):
        t = a + k * 0.32
        px, py = x + math.cos(t) * r * 0.95, y + math.sin(t) * r * 0.88
        d.arc(sc([(px - 3, py - 2.2), (px + 3, py + 2.2)]), math.degrees(t) - 70, math.degrees(t) + 70, fill=(48, 36, 22, 255), width=int(1.2 * S))
    # a few crumbs of sawdust kicked over the edge
    for _ in range(10):
        t = rng.uniform(0, 6.28); rr = r * rng.uniform(1.0, 1.4)
        cx, cy = x + math.cos(t) * rr, y + math.sin(t) * rr
        d.ellipse(sc([(cx - 0.7, cy - 0.7), (cx + 0.7, cy + 0.7)]), fill=(186, 160, 112, 220))


def tracks(variant):
    rng = random.Random(4071 + variant)
    im = new()
    a = rng.uniform(-0.9, 0.9) + (0 if variant != 1 else 1.4)
    pts = {0: 3, 1: 2, 2: 3}[variant]
    x0, y0 = 64 - math.cos(a) * 30, 64 - math.sin(a) * 30
    for k in range(pts):
        side = 1 if k % 2 else -1
        x = x0 + math.cos(a) * k * 30 - math.sin(a) * side * 9
        y = y0 + math.sin(a) * k * 30 + math.cos(a) * side * 9
        print_at(im, x, y, a, rng.uniform(11, 13), rng)
    d = ImageDraw.Draw(im)
    # straw carried along on its feet
    for _ in range(9 if variant == 2 else 5):
        x, y = rng.uniform(16, 112), rng.uniform(16, 112)
        t = rng.uniform(0, 3.14); L = rng.uniform(6, 12)
        d.line(sc([(x, y), (x + math.cos(t) * L, y + math.sin(t) * L)]), fill=(214, 186, 110, 255), width=int(0.9 * S))
    return im


for v, L in enumerate('ABC'):
    save(litter(v), 'PeanutShells', 'PeanutShells' + L)
    save(tracks(v), 'ElephantTracks', 'ElephantTracks' + L)
print('done')
