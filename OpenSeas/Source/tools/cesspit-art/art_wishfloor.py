# Round 421 of the perfect cesspit: the wishing floor's open coins (PitPlaces14.cs, the end of WishesLayout).
#   CoinRipple A/B/C   the coins drifted into ripples by the current: three or four wavy ridges of overlapping coins,
#                      new brass bright on the crests, green copper and black silver sunk in the troughs between
#   WishNotes A/B/C    two or three notes folded small, each weighted on the coins with a pebble, the ink run, one with
#                      a word still legible
#   128x128 each, drawn at 4x and brought down.
#   python art_wishfloor.py "<staged Textures>/OpenSeas/Cesspit/Features"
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



INK = (34, 28, 24, 255)
BRASS, BRASSL, COPPER, SILVER = (214, 176, 80), (250, 226, 150), (88, 140, 110), (70, 70, 76)


def coin(d, x, y, r, col, tilt):
    d.ellipse(sc([(x - r, y - r * tilt), (x + r, y + r * tilt)]), fill=col + (255,), outline=lerp(col, (20, 18, 14), 0.6) + (255,))
    d.ellipse(sc([(x - r * 0.6, y - r * tilt * 0.6), (x + r * 0.6, y + r * tilt * 0.6)]), outline=lerp(col, (20, 18, 14), 0.35) + (255,), width=max(1, int(0.4 * S)))


def ripple(seed):
    rnd = random.Random(seed)
    im = new()
    a = rnd.uniform(0, math.pi)
    ca, sa = math.cos(a), math.sin(a)
    R = lambda u, v: (64 + u * ca - v * sa, 64 + u * sa + v * ca)
    n = rnd.randint(3, 4)
    gap = 15
    # the troughs first: a soft dark wash of the old copper and silver
    for k in range(n + 1):
        v0 = (k - n / 2) * gap
        half = 34 - abs(k - n / 2) * 6
        tr = [R(u, v0 + 3 * math.sin(u / 9 + k)) for u in range(int(-half), int(half) + 1, 4)]
        blurred(im, lambda d, tr=tr: d.line(sc(tr), fill=(40, 70, 56, 45), width=int(5 * S)), 2.0)
    d = ImageDraw.Draw(im)
    for k in range(n):
        v0 = (k - n / 2 + 0.5) * gap
        half = 40 - abs(k - (n - 1) / 2) * 6
        for u in range(int(-half), int(half), 3):
            fade = 1 - abs(u) / half
            if rnd.random() > 0.35 + 0.65 * fade: continue
            for layer in range(3):                                     # the back of the ridge darker, the crest brass
                vv = v0 + 3 * math.sin(u / 9 + k) + (layer - 1) * 2.6 + rnd.uniform(-1, 1)
                x, y = R(u + rnd.uniform(-1.2, 1.2), vv)
                if layer == 0: col = COPPER if rnd.random() < 0.6 else SILVER
                elif layer == 1: col = lerp(BRASS, COPPER, rnd.random() * 0.5)
                else: col = BRASS if rnd.random() < 0.8 else lerp(BRASS, BRASSL, 0.5)
                coin(d, x, y, rnd.uniform(2.2, 3.0), col, rnd.uniform(0.55, 0.95))
            if rnd.random() < 0.3:                                     # a glint on the crest
                x, y = R(u, v0 + 3 * math.sin(u / 9 + k) + 3)
                d.line(sc([(x - 1.5, y), (x + 1.5, y)]), fill=(255, 250, 220, 230), width=max(1, int(0.6 * S)))
                d.line(sc([(x, y - 1.5), (x, y + 1.5)]), fill=(255, 250, 220, 230), width=max(1, int(0.6 * S)))
    return im


def note(im, x, y, a, rnd, word):
    ca, sa = math.cos(a), math.sin(a)
    w, h = rnd.uniform(26, 30), rnd.uniform(17, 20)
    R = lambda u, v: (x + u * ca - v * sa, y + u * sa + v * ca)
    pts = [R(-w / 2, -h / 2), R(w / 2, -h / 2 + rnd.uniform(-1, 1)), R(w / 2 + rnd.uniform(-1, 1), h / 2), R(-w / 2, h / 2)]
    blurred(im, lambda d: d.polygon(sc([(px + 1.5, py + 2) for px, py in pts]), fill=(20, 16, 10, 110)), 1.5)
    d = ImageDraw.Draw(im)
    d.polygon(sc(pts), fill=(222, 214, 190, 255), outline=INK)
    d.line(sc([R(0, -h / 2), R(0, h / 2)]), fill=(176, 166, 140, 255), width=max(1, int(0.7 * S)))     # the fold
    for k in range(5):                                                                               # run ink
        v = -h / 2 + 3 + k * 2.6
        u0, u1 = -w / 2 + 2, w / 2 - 2 - rnd.uniform(0, 6)
        blurred(im, lambda dd, v=v, u0=u0, u1=u1: dd.line(sc([R(u0, v), R(u1, v)]), fill=(60, 70, 120, 150), width=int(1.2 * S)), 0.6)
    d = ImageDraw.Draw(im)
    if word:
        for k, u in enumerate(range(-6, 7, 3)):                                                       # PLEASE, nearly
            px, py = R(u, -1)
            d.line(sc([(px, py - 1.4), (px, py + 1.4)]), fill=(30, 36, 80, 255), width=max(1, int(0.6 * S)))
            d.line(sc([(px, py - 1.4), (px + 1.2, py - 0.6)]), fill=(30, 36, 80, 255), width=max(1, int(0.6 * S)))
    # the pebble weighting it
    px, py = R(rnd.uniform(5, 9), rnd.uniform(3, 5))
    r = rnd.uniform(3.6, 4.6)
    d.ellipse(sc([(px - r, py - r * 0.8), (px + r, py + r * 0.8)]), fill=lerp((110, 104, 96), (150, 144, 132), rnd.random()) + (255,), outline=INK)
    d.ellipse(sc([(px - r * 0.6, py - r * 0.6), (px - r * 0.1, py - r * 0.25)]), fill=(200, 196, 186, 160))


def notes(seed):
    rnd = random.Random(seed)
    im = new()
    n = 2 + seed % 2
    spots = []
    for k in range(n):
        for _ in range(40):
            x, y = rnd.uniform(36, 92), rnd.uniform(36, 92)
            if all((x - a) ** 2 + (y - b) ** 2 > 28 ** 2 for a, b in spots): break
        spots.append((x, y))
    for k, (x, y) in enumerate(spots):
        note(im, x, y, rnd.uniform(-0.6, 0.6), rnd, k == 0 and seed % 3 == 0)
    return im


for i, L in enumerate('ABC'):
    save(ripple(4210 + i), 'CoinRipple', 'CoinRipple' + L)
    save(notes(4213 + i), 'WishNotes', 'WishNotes' + L)
print('ok')
