# Round 474 of the perfect cesspit: the drowned pigeon lofts' allotment ground (PitPlaces12.cs, the end of LoftLayout).
#   Moult A/B/C        in the grass round the lofts: feathers the birds dropped coming down onto the landing boards;
#                      grey and slate and blue-chequer contour feathers, curled white down, one long primary
#   SpiltCorn A/B/C    on the cinder paths near the lofts: the birds' mixture spilt from the scoop, yellow maize,
#                      green and grey peas, little dark tares, in a trail and a scatter
#   Dandelions A/B/C   in the allotment grass further off: toothed rosettes of leaves, a yellow head or two, and
#                      most of them gone to clocks, grey-white seed balls on their stalks
#   128x128 each, drawn at 4x and brought down.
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


def drop(lay, im, a=70):
    alpha = lay.split()[3].filter(ImageFilter.GaussianBlur(1.2 * S))
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(alpha.point(lambda v: v * a // 255))
    sh = ImageChops.offset(sh, int(1 * S), int(1.5 * S))
    im.alpha_composite(sh); im.alpha_composite(lay)


def wob(cx, cy, rx, ry, rng, n=28, w=0.12, rot=0.0):
    pts = []
    for i in range(n):
        a = i * 6.283 / n
        k = 1 + rng.uniform(-w, w)
        x, y = math.cos(a) * rx * k, math.sin(a) * ry * k
        pts.append((cx + x * math.cos(rot) - y * math.sin(rot), cy + x * math.sin(rot) + y * math.cos(rot)))
    return pts


def rotp(pts, cx, cy, a):
    ca, sa = math.cos(a), math.sin(a)
    return [(cx + (x - cx) * ca - (y - cy) * sa, cy + (x - cx) * sa + (y - cy) * ca) for x, y in pts]




def feather(o, rng, cx, cy, a, L, col, bars=False, wf=0.15):
    # a contour feather: a curved shaft, the vane either side, a few splits in it
    tip = (cx + math.cos(a) * L, cy + math.sin(a) * L)
    bend = rng.uniform(-0.12, 0.12)
    n = 20
    left, right, shaft = [], [], []
    for k in range(n + 1):
        t = k / n
        aa = a + bend * t
        x, y = cx + math.cos(aa) * L * t, cy + math.sin(aa) * L * t
        w = L * wf * (math.sin(math.pi * min(1.0, t * 0.9 + 0.1)) ** 0.6) * (0.15 if t < 0.12 else 1.0)
        nx, ny = -math.sin(aa), math.cos(aa)
        left.append((x + nx * w, y + ny * w)); right.append((x - nx * w * 0.6, y - ny * w * 0.6)); shaft.append((x, y))
    o.polygon(sc(left + right[::-1]), fill=col + (255,), outline=(40, 42, 50, 150))
    dk = tuple(max(0, v - 22) for v in col) + (255,); lt = tuple(min(255, v + 18) for v in col) + (255,)
    for k in range(2, n - 1):                                                 # the barbs, swept to the tip
        o.line(sc([shaft[k], left[min(n, k + 2)]]), fill=dk if k % 2 else lt, width=int(0.45 * S))
        o.line(sc([shaft[k], right[min(n, k + 2)]]), fill=dk if k % 2 else lt, width=int(0.45 * S))
    for k in range(3):                                                        # the fluff at the base
        o.line(sc([shaft[1], (shaft[1][0] + rng.uniform(-3, 3), shaft[1][1] + rng.uniform(-3, 3))]), fill=(220, 220, 216, 220), width=int(0.6 * S))
    if bars:
        for t in (0.55, 0.72):
            k = int(t * n)
            o.line(sc([left[k], right[k]]), fill=(40, 42, 50, 255), width=int(1.6 * S))
    for k in range(rng.randint(1, 3)):                                        # splits in the vane
        j = rng.randint(4, n - 3)
        side = left if rng.random() < 0.5 else right
        o.line(sc([shaft[j], side[j + 1]]), fill=OL, width=int(0.5 * S))
    o.line(sc(shaft), fill=(226, 224, 214, 255), width=int(0.8 * S))
    o.line(sc([shaft[0], (cx - math.cos(a) * 3, cy - math.sin(a) * 3)]), fill=(226, 224, 214, 255), width=int(0.9 * S))


def down(o, rng, cx, cy, r):
    o.ellipse(sc([(cx - r * 0.7, cy - r * 0.7), (cx + r * 0.7, cy + r * 0.7)]), fill=(236, 236, 232, 120))
    for k in range(18):
        a = rng.uniform(0, 6.28); d = r * rng.uniform(0.6, 1.1)
        m = (cx + math.cos(a + 0.4) * d * 0.5, cy + math.sin(a + 0.4) * d * 0.5)
        o.line(sc([(cx, cy), m, (cx + math.cos(a) * d, cy + math.sin(a) * d)]), fill=(240, 240, 236, 220), width=int(0.6 * S))
    o.ellipse(sc([(cx - 1.2, cy - 1.2), (cx + 1.2, cy + 1.2)]), fill=(200, 198, 190, 255))


GREYS = ((146, 152, 164), (112, 120, 136), (170, 174, 182), (92, 96, 112))


def moult(i, seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); o = ImageDraw.Draw(lay)
    n = (5, 7, 4)[i]
    for k in range(n):
        feather(o, rng, 64 + rng.uniform(-36, 26), 64 + rng.uniform(-30, 30), rng.uniform(0, 6.28), rng.uniform(18, 26), rng.choice(GREYS), bars=(rng.random() < 0.3))
    if i != 1:                                                                # the long primary
        feather(o, rng, 30 + rng.uniform(-4, 4), 98, -0.6 + rng.uniform(-0.3, 0.3), 58, (70, 74, 88), wf=0.09)
    for k in range((4, 6, 3)[i]):
        down(o, rng, 64 + rng.uniform(-40, 40), 64 + rng.uniform(-40, 40), rng.uniform(3, 5))
    drop(lay, im, 70)
    return im


def maize(o, rng, x, y):
    a = rng.uniform(0, 6.28)
    pts = rotp([(x - 2.2, y - 1.8), (x + 2.4, y - 1.4), (x + 2.4, y + 1.4), (x - 2.2, y + 1.8)], x, y, a)
    o.polygon(sc(pts), fill=rng.choice(((226, 178, 60), (214, 160, 48), (236, 196, 84))) + (255,), outline=OL)


def pea(o, rng, x, y):
    r = rng.uniform(1.6, 2.1)
    o.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rng.choice(((132, 150, 86), (156, 150, 116), (112, 128, 76))) + (255,), outline=OL)
    o.ellipse(sc([(x - r * 0.5, y - r * 0.6), (x - r * 0.1, y - r * 0.2)]), fill=(200, 204, 160, 255))


def tare(o, rng, x, y):
    o.ellipse(sc([(x - 1.1, y - 1.1), (x + 1.1, y + 1.1)]), fill=(52, 40, 34, 255))


def corn(i, seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); o = ImageDraw.Draw(lay)
    if i == 0:                                                                # a trail, the way the man walked
        pts = [(20 + t * 88, 70 + math.sin(t * 3.0) * 14) for t in [k / 60.0 for k in range(61)]]
        spots = [(x + rng.gauss(0, 4 + 6 * (1 - abs(x - 64) / 64)), y + rng.gauss(0, 4)) for x, y in pts for _ in range(2)]
    elif i == 1:                                                              # a heap where the scoop went over
        spots = [(64 + rng.gauss(0, 13), 64 + rng.gauss(0, 10)) for _ in range(140)]
    else:                                                                     # two splashes
        spots = [(44 + rng.gauss(0, 9), 52 + rng.gauss(0, 8)) for _ in range(60)] + [(86 + rng.gauss(0, 8), 82 + rng.gauss(0, 7)) for _ in range(50)]
    for x, y in spots:
        if not (8 < x < 120 and 8 < y < 120): continue
        r = rng.random()
        if r < 0.45: maize(o, rng, x, y)
        elif r < 0.82: pea(o, rng, x, y)
        else: tare(o, rng, x, y)
    drop(lay, im, 60)
    return im


def rosette(o, rng, cx, cy, r):
    for k in range(9):
        a = k * 0.698 + rng.uniform(-0.2, 0.2); L = r * rng.uniform(0.9, 1.2)
        pts = []
        N = 12
        def wd(t, j, side):                                                   # toothed, the teeth pointing back: the lion's teeth
            base = r * 0.07 + r * 0.06 * t
            return base * (2.6 if (j + side) % 3 == 0 else 1.0) * (1.0 if t < 0.92 else 0.5)
        for j in range(N + 1):
            t = j / float(N)
            w = wd(t, j, 0) * min(1.0, t * 5)
            x, y = cx + math.cos(a) * L * t, cy + math.sin(a) * L * t
            pts.append((x - math.sin(a) * w, y + math.cos(a) * w))
        for j in range(N, -1, -1):
            t = j / float(N)
            w = wd(t, j, 1) * min(1.0, t * 5)
            x, y = cx + math.cos(a) * L * t, cy + math.sin(a) * L * t
            pts.append((x + math.sin(a) * w, y - math.cos(a) * w))
        o.polygon(sc(pts), fill=rng.choice(((88, 128, 64), (76, 116, 56), (100, 138, 70))) + (255,), outline=OL)
        o.line(sc([(cx, cy), (cx + math.cos(a) * L * 0.9, cy + math.sin(a) * L * 0.9)]), fill=(140, 168, 110, 255), width=int(0.5 * S))


def clock(o, rng, x0, y0, x1, y1):
    o.line(sc([(x0, y0), (x1, y1)]), fill=(150, 170, 120, 255), width=int(1.0 * S))
    o.ellipse(sc([(x1 - 7.5, y1 - 7.5), (x1 + 7.5, y1 + 7.5)]), fill=(236, 236, 230, 90))
    o.ellipse(sc([(x1 - 6, y1 - 6), (x1 + 6, y1 + 6)]), fill=(240, 240, 234, 80))
    for k in range(48):                                                       # the seed ball
        a = k * 0.1309 + rng.uniform(-0.05, 0.05); d = rng.uniform(6.2, 7.6)
        o.line(sc([(x1, y1), (x1 + math.cos(a) * d, y1 + math.sin(a) * d)]), fill=(232, 232, 226, 200), width=int(0.5 * S))
        o.ellipse(sc([(x1 + math.cos(a) * d - 0.7, y1 + math.sin(a) * d - 0.7), (x1 + math.cos(a) * d + 0.7, y1 + math.sin(a) * d + 0.7)]), fill=(246, 246, 240, 230))
    o.ellipse(sc([(x1 - 1.3, y1 - 1.3), (x1 + 1.3, y1 + 1.3)]), fill=(120, 104, 80, 255))


def bloom(o, rng, x0, y0, x1, y1):
    o.line(sc([(x0, y0), (x1, y1)]), fill=(150, 170, 120, 255), width=int(1.0 * S))
    for k in range(22):
        a = k * 0.2856
        for rr, col in ((5.2, (232, 184, 40)), (3.4, (246, 208, 60))):
            o.line(sc([(x1, y1), (x1 + math.cos(a) * rr, y1 + math.sin(a) * rr)]), fill=col + (255,), width=int(1.0 * S))
    o.ellipse(sc([(x1 - 1.6, y1 - 1.6), (x1 + 1.6, y1 + 1.6)]), fill=(214, 150, 30, 255))


def dandelions(i, seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); o = ImageDraw.Draw(lay)
    plants = ((64, 66),) if i == 0 else ((46, 50), (86, 84)) if i == 1 else ((40, 80), (78, 46), (92, 96))
    for cx, cy in plants:
        rosette(o, rng, cx, cy, rng.uniform(16, 22))
    for cx, cy in plants:
        for k in range(rng.randint(2, 3)):
            a = rng.uniform(0, 6.28); L = rng.uniform(12, 22)
            ex, ey = cx + math.cos(a) * L, cy + math.sin(a) * L
            if rng.random() < 0.72: clock(o, rng, cx, cy, ex, ey)
            else: bloom(o, rng, cx, cy, ex, ey)
    drop(lay, im, 75)
    return im


for i, L in enumerate('ABC'):
    save(moult(i, 4740 + i), 'Moult', 'Moult' + L)
    save(corn(i, 47400 + i), 'SpiltCorn', 'SpiltCorn' + L)
    save(dandelions(i, 474000 + i), 'Dandelions', 'Dandelions' + L)
