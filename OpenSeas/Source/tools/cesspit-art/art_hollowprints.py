# Round 410 of the perfect cesspit: the hollow moon's bootprints and craterlets (PitPlacesH.cs, HollowLayout).
#   BootPrints A/B/C   out on the grey dust: a line of the walkers' prints, as crisp as the day they were made because
#                      nothing here ever moves the dust, each a deep ribbed sole with a heel, left and right and left,
#                      one trail turning, one where they stood and shuffled
#   Craterlets A/B/C   on the dark seas: little fresh craters, each a pale raised rim, a dark floor and the bright splash
#                      of rays thrown out round it, sharper and whiter than anything else on the moon
#   128x128 each, drawn at 4x and brought down.
#   python art_hollowprints.py "<staged Textures>/OpenSeas/Cesspit/Features"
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

DUST = (150, 146, 140)
SEA = (72, 70, 76)


def boot(im, x, y, a, foot, L=14.0):
    # one print: a rounded sole and a separate heel, sunk in the dust, its floor ribbed across; the lit lip on one side
    ca, sa = math.cos(a), math.sin(a)
    P = lambda u, v: (x + ca * u - sa * v, y + sa * u + ca * v)
    side = 1 if foot else -1
    sole = spline([P(L * 0.05, -L * 0.2), P(L * 0.45, -L * 0.22), P(L * 0.55, 0), P(L * 0.45, L * 0.22), P(L * 0.05, L * 0.2), P(-L * 0.05, 0), P(L * 0.05, -L * 0.2)], 6)
    heel = spline([P(-L * 0.18, -L * 0.18), P(-L * 0.45, -L * 0.18), P(-L * 0.52, 0), P(-L * 0.45, L * 0.18), P(-L * 0.18, L * 0.18), P(-L * 0.12, 0), P(-L * 0.18, -L * 0.18)], 6)
    for part in (sole, heel):
        blurred_on(im, lambda d: d.polygon(sc([(px + 0.8, py + 1.0) for px, py in part]), fill=(196, 192, 184, 150)), 0.5, DUST)
        d = ImageDraw.Draw(im)
        d.polygon(sc(part), fill=(98, 94, 90, 235))
        d.line(sc(part), fill=(70, 66, 64, 255), width=max(1, int(0.6 * S)))
    d = ImageDraw.Draw(im)
    # the ribs of the sole and the heel
    for k in range(6):
        u = L * (0.08 + k * 0.08)
        d.line(sc([P(u, -L * 0.17), P(u, L * 0.17)]), fill=(132, 128, 122, 220), width=max(1, int(0.7 * S)))
    for k in range(3):
        u = -L * (0.22 + k * 0.09)
        d.line(sc([P(u, -L * 0.14), P(u, L * 0.14)]), fill=(132, 128, 122, 220), width=max(1, int(0.7 * S)))


def prints(variant):
    rng = random.Random(4101 + variant)
    im = new()
    if variant == 0:
        # a straight trail across
        x, y, a = 16, 96, -0.46
        for k in range(7):
            off = 5.4 * (1 if k % 2 else -1)
            boot(im, x - math.sin(a) * off, y + math.cos(a) * off, a + rng.uniform(-0.08, 0.08), k % 2 == 0)
            x += math.cos(a) * 17; y += math.sin(a) * 17
    elif variant == 1:
        # a trail that turns
        x, y, a = 18, 30, 0.2
        for k in range(7):
            off = 5.4 * (1 if k % 2 else -1)
            boot(im, x - math.sin(a) * off, y + math.cos(a) * off, a + rng.uniform(-0.08, 0.08), k % 2 == 0)
            x += math.cos(a) * 16; y += math.sin(a) * 16
            a += 0.24
    else:
        # where they stood a while, shuffling, and walked off
        spots = []
        for k in range(5):
            for _t in range(40):
                bx, by = 46 + rng.uniform(-18, 18), 50 + rng.uniform(-16, 16)
                if all((bx - u) ** 2 + (by - v) ** 2 > 13 ** 2 for u, v in spots): spots.append((bx, by)); break
        for k, (bx, by) in enumerate(spots):
            boot(im, bx, by, rng.uniform(0, 6.28), k % 2 == 0)
        x, y, a = 58, 62, 0.9
        for k in range(4):
            off = 5.4 * (1 if k % 2 else -1)
            x += math.cos(a) * 16; y += math.sin(a) * 16
            boot(im, x - math.sin(a) * off, y + math.cos(a) * off, a, k % 2 == 0)
    return im


def craterlet(im, rng, x, y, r):
    # the bright splash first: many thin rays of white thrown out, uneven, some long, over a soft pale halo
    rays = new(); rd = ImageDraw.Draw(rays)
    rd.ellipse(sc([(x - r * 2.2, y - r * 2.2), (x + r * 2.2, y + r * 2.2)]), fill=(214, 212, 204, 80))
    for k in range(rng.randint(16, 24)):
        a = rng.uniform(0, 6.28); L = r * rng.uniform(2.0, 5.2); w = r * rng.uniform(0.1, 0.24)
        tip = (x + math.cos(a) * L, y + math.sin(a) * L)
        b0 = (x + math.cos(a + 1.57) * w, y + math.sin(a + 1.57) * w)
        b1 = (x + math.cos(a - 1.57) * w, y + math.sin(a - 1.57) * w)
        rd.polygon(sc([b0, tip, b1]), fill=(226, 224, 216, rng.randint(70, 130)))
    rays = rays.filter(ImageFilter.GaussianBlur(0.7 * S))
    im.alpha_composite(rays)
    d = ImageDraw.Draw(im)
    # the rim, pale; the floor dark, its inner wall lit on the far side, the shadow a crescent on the near
    d.ellipse(sc([(x - r * 1.18, y - r * 1.18), (x + r * 1.18, y + r * 1.18)]), fill=(206, 204, 198, 255))
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(44, 42, 48, 255))
    o = r * 0.28
    d.ellipse(sc([(x - r * 0.8 + o, y - r * 0.8 + o), (x + r * 0.8 + o, y + r * 0.8 + o)]), fill=(112, 110, 114, 255))
    d.ellipse(sc([(x - r * 0.45 + o, y - r * 0.45 + o), (x + r * 0.45 + o, y + r * 0.45 + o)]), fill=(96, 94, 98, 255))
    d.arc(sc([(x - r * 1.18, y - r * 1.18), (x + r * 1.18, y + r * 1.18)]), 20, 200, fill=(250, 250, 246, 255), width=max(1, int(0.9 * S)))


def craterlets(variant):
    rng = random.Random(4111 + variant)
    im = new()
    spots = {0: [(64, 64, 9)], 1: [(46, 54, 7), (84, 80, 5)], 2: [(40, 46, 5), (78, 52, 6.5), (58, 88, 4), (92, 92, 3.2)]}[variant]
    for x, y, r in spots:
        craterlet(im, rng, x, y, r)
    return im


for v, L in enumerate('ABC'):
    save(prints(v), 'BootPrints', 'BootPrints' + L)
    save(craterlets(v), 'Craterlets', 'Craterlets' + L)
print('done')
