# Round 424 of the perfect cesspit: the bone choir's open sand (PitPlacesF.cs, the end of BoneLayout).
#   HumRings A/B/C   the bone sand combed into rings by the hum: three to five low ridges round a chip of bone the
#                    sand turned about, each ridge a pale crest with its shadow under it, broken here and there
#   Ossicles A/B/C   a little drift of the ear bones of the great dead in the silt: hammers, anvils and stirrups,
#                    ivory, the size of a thumb joint, lying where the current left them
#   128x128 each, drawn at 4x and brought down.
#   python art_bonesand.py "<staged Textures>/OpenSeas/Cesspit/Features"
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

IV, IVD, IVL = (232, 222, 196, 255), (150, 132, 102, 255), (250, 246, 232, 255)


def rings(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-6, 6), 64 + rnd.uniform(-6, 6)
    n = rnd.randint(3, 5); sq = rnd.uniform(0.75, 0.95); tilt = rnd.uniform(0, math.pi)
    def ring_pts(r, a0, a1):
        out = []
        for k in range(40):
            a = a0 + (a1 - a0) * k / 39.0
            rr = r * (1 + 0.04 * math.sin(a * 5 + seed))
            x, y = math.cos(a) * rr, math.sin(a) * rr * sq
            out.append((cx + x * math.cos(tilt) - y * math.sin(tilt), cy + x * math.sin(tilt) + y * math.cos(tilt)))
        return out
    arcs = []
    for i in range(n):
        r = 12 + i * 10 + rnd.uniform(-1.5, 1.5)
        a = rnd.uniform(0, 2 * math.pi)
        while a < rnd.uniform(0, 2 * math.pi) + 2 * math.pi * 1.0:
            L = rnd.uniform(1.2, 2.8)
            arcs.append((r, a, a + L, max(40, 120 - i * 18)))
            a += L + rnd.uniform(0.15, 0.5)
    # the shadow side of each ridge, then its crest
    blurred(im, lambda d: [d.line(sc([(x + 0.8, y + 1.4) for x, y in ring_pts(r, a0, a1)]), fill=(120, 104, 76, al), width=int(2.4 * S), joint='curve') for r, a0, a1, al in arcs], 0.8)
    blurred(im, lambda d: [d.line(sc(ring_pts(r, a0, a1)), fill=(252, 246, 228, al + 40), width=int(1.6 * S), joint='curve') for r, a0, a1, al in arcs], 0.5)
    # the chip of bone the sand turned about
    shadow(im, cx, cy, 4, 3, 90)
    d = ImageDraw.Draw(im)
    pts = [(cx + math.cos(a) * rnd.uniform(2.2, 4.2), cy + math.sin(a) * rnd.uniform(1.8, 3.2)) for a in [k * 2 * math.pi / 7 for k in range(7)]]
    d.polygon(sc(pts), fill=IV, outline=IVD)
    return im


def hammer(d, x, y, a, s):
    # the malleus: a round head on a neck, a long tapering handle
    ca, sa = math.cos(a), math.sin(a)
    P = lambda u, v: (x + (u * ca - v * sa) * s, y + (u * sa + v * ca) * s)
    d.polygon(sc(ribbon([P(-6, 0), P(-2, 0.4), P(3, 0.2), P(7, -0.4)], 3.4 * s, 1.2 * s)), fill=IV, outline=IVD)
    hx, hy = P(-7, 0)
    d.ellipse(sc([(hx - 3 * s, hy - 3 * s), (hx + 3 * s, hy + 3 * s)]), fill=IV, outline=IVD)
    d.ellipse(sc([(hx - 1.8 * s, hy - 2.2 * s), (hx + 0.2 * s, hy - 0.4 * s)]), fill=IVL)


def anvil(d, x, y, a, s):
    # the incus: a blocky body like a molar, two legs of unequal length
    ca, sa = math.cos(a), math.sin(a)
    P = lambda u, v: (x + (u * ca - v * sa) * s, y + (u * sa + v * ca) * s)
    d.polygon(sc(ribbon([P(0, 0), P(2, 4), P(3, 8)], 2.4 * s, 1.0 * s)), fill=IV, outline=IVD)
    d.polygon(sc(ribbon([P(0, 0), P(4, 1.5), P(6, 2.5)], 2.4 * s, 1.2 * s)), fill=IV, outline=IVD)
    body = [P(-4, -3), P(1, -4), P(3, -1), P(2, 2), P(-3, 2.5), P(-5, 0)]
    d.polygon(sc(body), fill=IV, outline=IVD)
    d.line(sc([P(-3, -1), P(0, -2)]), fill=IVL, width=max(1, int(0.8 * S)))


def stirrup(d, x, y, a, s):
    # the stapes: an arch of two thin limbs on an oval footplate, a little head on top
    ca, sa = math.cos(a), math.sin(a)
    P = lambda u, v: (x + (u * ca - v * sa) * s, y + (u * sa + v * ca) * s)
    arch = spline([P(-4, 4), P(-3.4, -1), P(0, -4), P(3.4, -1), P(4, 4)], 8)
    d.line(sc(arch), fill=IVD, width=int(2.4 * s * S), joint='curve')
    d.line(sc(arch), fill=IV, width=max(1, int(1.4 * s * S)), joint='curve')
    fp = [P(-5.4, 4), P(0, 3), P(5.4, 4), P(0, 6.2)]
    d.polygon(sc(spline(fp + [fp[0]], 6)), fill=IV, outline=IVD)
    hx, hy = P(0, -5.4)
    d.ellipse(sc([(hx - 1.6 * s, hy - 1.6 * s), (hx + 1.6 * s, hy + 1.6 * s)]), fill=IV, outline=IVD)


def ossicles(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-8, 8), 64 + rnd.uniform(-8, 8)
    bones = []
    for _ in range(rnd.randint(4, 6)):
        for t in range(40):
            a = rnd.uniform(0, 2 * math.pi); r = abs(rnd.gauss(0, 26))
            x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.8
            if 26 < x < 102 and 26 < y < 102 and all((x - bx) ** 2 + (y - by) ** 2 > 520 for bx, by, _, _, _ in bones):
                bones.append((x, y, rnd.uniform(0, 2 * math.pi), rnd.uniform(1.5, 1.9), rnd.choice((hammer, anvil, stirrup)))); break
    # a little silt drifted against them, then their shadows, then the bones
    blurred(im, lambda d: [d.ellipse(sc([(x - 12, y - 8), (x + 12, y + 8)]), fill=(214, 204, 178, 60)) for x, y, _, _, _ in bones], 4.0)
    for x, y, a, s, f in bones: shadow(im, x, y, 7 * s, 5 * s, 80)
    d = ImageDraw.Draw(im)
    for x, y, a, s, f in bones: f(d, x, y, a, s)
    for _ in range(14):                                                         # a few broken crumbs
        x, y = cx + rnd.gauss(0, 20), cy + rnd.gauss(0, 16)
        if 14 < x < 114 and 14 < y < 114:
            r = rnd.uniform(0.8, 1.6); d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=IV[:3] + (200,))
    return im


for i, L in enumerate('ABC'):
    save(rings(4240 + i), 'HumRings', 'HumRings' + L)
    save(ossicles(4243 + i), 'Ossicles', 'Ossicles' + L)
print('ok')
