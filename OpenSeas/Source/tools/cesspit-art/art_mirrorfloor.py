# Round 432 of the perfect cesspit: the hall of mirrors' bare floor (PitPlacesH.cs, the end of MirrorLayout).
#   SeaGlass A/B/C     on the glass sand round the oval: sea glass, pebbles of broken bottle worn round and frosted by
#                      the sand, bottle green, brown, the rare blue and the white, a stopper and a bottle's lip among them
#   PalmPrints A/B/C   on the mirror oval: hand prints, palms and spread fingers, pressed against the glass from the other
#                      side of it, misted at the edges as a breath would be, two or three hands together
#   128x128 each, drawn at 4x and brought down.
#   python art_mirrorfloor.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


SG_COLS = [(90, 170, 110), (120, 190, 130), (140, 96, 50), (100, 150, 210), (226, 236, 232), (70, 140, 90)]


def seaglass(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-6, 6), 64 + rnd.uniform(-6, 6)
    pebs = []
    for _ in range(rnd.randint(9, 14)):
        for t in range(40):
            a = rnd.uniform(0, 2 * math.pi); r = abs(rnd.gauss(0, 22))
            x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.85
            R = rnd.uniform(4.0, 7.5)
            if 14 < x < 114 and 14 < y < 114 and all((x - a2) ** 2 + (y - b2) ** 2 > (R + r2 + 1) ** 2 for a2, b2, r2 in pebs):
                pebs.append((x, y, R)); break
    blurred(im, lambda d: [d.ellipse(sc([(x - R, y - R * 0.7 + 1.5), (x + R, y + R * 0.7 + 1.5)]), fill=(0, 0, 0, 70)) for x, y, R in pebs], 1.6)
    d = ImageDraw.Draw(im)
    for i, (x, y, R) in enumerate(pebs):
        col = SG_COLS[0] if rnd.random() < 0.35 else rnd.choice(SG_COLS)
        rot = rnd.uniform(0, 2 * math.pi)
        pts = []
        for k in range(14):
            a = 2 * math.pi * k / 14
            rr = R * (0.8 + 0.25 * math.sin(a * 3 + rot) * 0.6)
            pts.append((x + math.cos(a + rot) * rr, y + math.sin(a + rot) * rr * 0.75))
        d.polygon(sc(pts), fill=col + (215,))
        # frosted: a paler milky skin, clearer in the middle where it is thickest
        d.polygon(sc(pts), outline=tuple(min(255, c + 60) for c in col) + (230,))
        d.ellipse(sc([(x - R * 0.45, y - R * 0.35), (x + R * 0.1, y + R * 0.05)]), fill=(255, 255, 255, 120))
    # a stopper and a bottle's lip
    if seed % 2 == 0:
        x, y = cx + rnd.uniform(-14, 14), cy + rnd.uniform(-14, 14)
        d.ellipse(sc([(x - 6, y - 6), (x + 6, y + 6)]), outline=(110, 180, 130, 230), width=int(2.2 * S))
        d.ellipse(sc([(x - 3.6, y - 3.6), (x + 3.6, y + 3.6)]), outline=(200, 240, 210, 140), width=max(1, int(0.7 * S)))
    else:
        x, y = cx + rnd.uniform(-14, 14), cy + rnd.uniform(-14, 14)
        d.ellipse(sc([(x - 4, y - 3), (x + 4, y + 3)]), fill=(220, 230, 236, 230), outline=(150, 160, 170, 255))
        d.rectangle(sc([(x - 2, y - 7), (x + 2, y - 2)]), fill=(210, 220, 230, 230), outline=(150, 160, 170, 255))
    return im


def hand(d, x, y, a, size, alpha, rnd):
    ca, sa = math.cos(a), math.sin(a)
    def P(u, v): return (x + (u * ca - v * sa) * size, y + (u * sa + v * ca) * size)
    col = (236, 240, 246, alpha)
    # the palm
    palm = [P(u, v) for u, v in [(-6, -5), (4, -6), (7, -2), (6, 5), (-2, 7), (-7, 3)]]
    d.polygon(sc(spline(palm + [palm[0]], 4)), fill=col)
    # the fingers, spread
    for k, (ang, L) in enumerate([(-0.9, 7), (-0.32, 10), (0.0, 11), (0.3, 10), (0.6, 8)]):
        base = P(5, -5.4 + (k - 1) * 3.4) if k else P(-1, -5)
        b = a + (-1.05 if k == 0 else ang)
        tip = (base[0] + math.cos(b) * L * size, base[1] + math.sin(b) * L * size)
        d.line(sc([base, tip]), fill=col, width=int(2.9 * size * S))
        d.ellipse(sc([(tip[0] - 1.45 * size, tip[1] - 1.45 * size), (tip[0] + 1.45 * size, tip[1] + 1.45 * size)]), fill=col)
        # the lines of the fingertip, a print
        for j in range(3):
            r = (0.4 + j * 0.35) * size
            d.arc(sc([(tip[0] - r, tip[1] - r), (tip[0] + r, tip[1] + r)]), 0, 300, fill=(255, 255, 255, alpha // 2), width=max(1, int(0.3 * S)))


def palms(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-6, 6), 64 + rnd.uniform(-6, 6)
    mist = new(); md = ImageDraw.Draw(mist)
    n = rnd.randint(2, 3)
    spots = []
    for k in range(n):
        x, y = cx + (k - (n - 1) / 2.0) * 34 + rnd.uniform(-4, 4), cy + rnd.uniform(-12, 12)
        spots.append((x, y, -math.pi / 2 + rnd.uniform(-0.5, 0.5) + (k - 1) * 0.25, rnd.uniform(1.05, 1.3)))
    for x, y, a, s in spots:
        md.ellipse(sc([(x - 20 * s, y - 20 * s), (x + 20 * s, y + 18 * s)]), fill=(230, 236, 244, 70))
    im.alpha_composite(mist.filter(ImageFilter.GaussianBlur(5 * S)))
    lay = new(); ld = ImageDraw.Draw(lay)
    for x, y, a, s in spots:
        hand(ld, x, y, a, s, 150, rnd)
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(0.6 * S)))
    # a smear where one was dragged down the glass
    d = ImageDraw.Draw(im)
    x, y, a, s = spots[-1]
    for k in range(4):
        d.line(sc([(x - 6 + k * 4, y + 8 * s), (x - 7 + k * 4, y + 24 * s)]), fill=(236, 240, 246, 60), width=int(1.6 * S))
    return im


for i, L in enumerate('ABC'):
    save(seaglass(4320 + i), 'SeaGlass', 'SeaGlass' + L)
    save(palms(4323 + i), 'PalmPrints', 'PalmPrints' + L)
print('ok')
