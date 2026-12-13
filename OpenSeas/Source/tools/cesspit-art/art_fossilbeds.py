# Round 429 of the perfect cesspit: the fossil beds' open strata (PitPlacesH.cs, the end of FossilLayout).
#   SmallAmmonites A/B/C  weathering out of one band: little ammonites, a few fingers across, coiled and ribbed, some
#                         whole and some broken through so the chambers show, amber or grey with the iron in them
#   CrinoidBeads A/B/C    weathering out of the other: sea-lily stems, lengths of little round discs strung like
#                         beads, single star-shaped beads loose about them, and on one a crown with its arms folded
#   128x128 each, drawn at 4x and brought down.
#   python art_fossilbeds.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def ammonite(d, x, y, R, rot, col, dark, light, broken, rnd):
    # a planispiral shell: the whorls as a spiral band, ribbed across, the last whorl the widest
    turns = 3.2
    pts_o, pts_i = [], []
    N = 120
    for k in range(N + 1):
        t = k / float(N)
        a = rot + t * turns * 2 * math.pi
        r_o = R * math.exp(-(1 - t) * turns * 0.62)
        r_i = r_o * 0.56
        pts_o.append((x + math.cos(a) * r_o, y + math.sin(a) * r_o))
        pts_i.append((x + math.cos(a) * r_i, y + math.sin(a) * r_i))
    d.ellipse(sc([(x - R, y - R), (x + R, y + R)]), fill=dark + (255,))
    d.ellipse(sc([(x - R + 0.8, y - R + 0.8), (x + R - 0.8, y + R - 0.8)]), fill=col + (255,))
    for k in range(4, N + 1, 3):                                             # the ribs across each whorl
        d.line(sc([pts_i[k], pts_o[k]]), fill=dark + (200,), width=max(1, int(0.55 * S)))
    d.line(sc(pts_i[N // 4:]), fill=dark + (255,), width=max(1, int(0.8 * S)))   # the suture of the whorls
    d.ellipse(sc([(x - R * 0.12, y - R * 0.12), (x + R * 0.12, y + R * 0.12)]), fill=dark + (255,))
    # light on the upper side
    d.arc(sc([(x - R + 1, y - R + 1), (x + R - 1, y + R - 1)]), 190, 300, fill=light + (200,), width=max(1, int(0.9 * S)))
    if broken:
        # half of the last whorl broken away: the chambers show, their walls frilled
        a0 = rot + rnd.uniform(0, 2 * math.pi)
        for k in range(5):
            a = a0 + k * 0.32
            r1, r2 = R * 0.6, R * 0.98
            p1 = (x + math.cos(a) * r1, y + math.sin(a) * r1); p2 = (x + math.cos(a) * r2, y + math.sin(a) * r2)
            d.line(sc([p1, p2]), fill=light + (255,), width=max(1, int(0.9 * S)))
            mx, my = (p1[0] + p2[0]) / 2, (p1[1] + p2[1]) / 2
            d.ellipse(sc([(mx - 0.8, my - 0.8), (mx + 0.8, my + 0.8)]), fill=light + (255,))


def ammonites(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-6, 6), 64 + rnd.uniform(-6, 6)
    spots = []
    for _ in range(rnd.randint(4, 6)):
        for t in range(40):
            a = rnd.uniform(0, 2 * math.pi); r = abs(rnd.gauss(0, 20))
            x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.85
            R = rnd.uniform(5.5, 10)
            if 18 < x < 110 and 18 < y < 110 and all((x - a2) ** 2 + (y - b2) ** 2 > (R + r2 + 2) ** 2 for a2, b2, r2 in spots):
                spots.append((x, y, R)); break
    # the matrix they are weathering out of: a pale crust round each
    blurred(im, lambda d: [d.ellipse(sc([(x - R * 1.5, y - R * 1.3), (x + R * 1.5, y + R * 1.3)]), fill=(200, 186, 150, 120)) for x, y, R in spots], 2.5)
    d = ImageDraw.Draw(im)
    for x, y, R in spots:
        shadow(im, x + 1, y + 1.5, R, R * 0.8, 90)
        d = ImageDraw.Draw(im)
        if rnd.random() < 0.6: col, dark, light = (190, 140, 76), (110, 76, 40), (236, 200, 140)    # amber, iron-stained
        else: col, dark, light = (150, 150, 146), (84, 84, 84), (210, 210, 204)                     # grey
        ammonite(d, x, y, R, rnd.uniform(0, 2 * math.pi), col, dark, light, rnd.random() < 0.35, rnd)
    # chips of shell and grit about them
    for _ in range(30):
        x, y = cx + rnd.gauss(0, 22), cy + rnd.gauss(0, 18)
        r = rnd.uniform(0.6, 1.4)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(170, 150, 110, 200))
    return im


def crinoids(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-6, 6), 64 + rnd.uniform(-6, 6)
    col, dark, light = (172, 148, 112), (74, 60, 44), (226, 210, 176)
    stems = []
    for _ in range(rnd.randint(3, 5)):
        a = rnd.uniform(0, 2 * math.pi)
        x, y = cx + rnd.gauss(0, 16), cy + rnd.gauss(0, 14)
        L = rnd.uniform(18, 36)
        pts = spline([(x - math.cos(a) * L / 2, y - math.sin(a) * L / 2), (x + rnd.uniform(-3, 3), y + rnd.uniform(-3, 3)), (x + math.cos(a) * L / 2, y + math.sin(a) * L / 2)], 12)
        stems.append(pts)
    blurred(im, lambda d: [d.line(sc(pts), fill=(0, 0, 0, 70), width=int(6 * S)) for pts in stems], 2.0)
    d = ImageDraw.Draw(im)
    for pts in stems:
        w = rnd.uniform(3.8, 5.0)
        d.line(sc(pts), fill=dark + (255,), width=int((w + 1) * S))
        d.line(sc(pts), fill=col + (255,), width=int(w * S))
        # the beads: a fine line across the stem every little way
        acc = 0.0
        for k in range(1, len(pts)):
            x0, y0 = pts[k - 1]; x1, y1 = pts[k]
            seg = math.hypot(x1 - x0, y1 - y0); acc += seg
            if acc >= 1.7:
                acc = 0.0
                ang = math.atan2(y1 - y0, x1 - x0) + math.pi / 2
                d.line(sc([(x1 - math.cos(ang) * w / 2, y1 - math.sin(ang) * w / 2), (x1 + math.cos(ang) * w / 2, y1 + math.sin(ang) * w / 2)]), fill=dark + (220,), width=max(1, int(0.5 * S)))
        # a sheen along the top of it
        d.line(sc([(x, y - w * 0.22) for x, y in pts]), fill=light + (170,), width=max(1, int(0.8 * S)))
    # loose star beads: the pentagon discs, St Cuthbert's beads
    for _ in range(rnd.randint(7, 11)):
        x, y = cx + rnd.gauss(0, 22), cy + rnd.gauss(0, 18)
        if not (12 < x < 116 and 12 < y < 116): continue
        r = rnd.uniform(2.6, 3.8); rot = rnd.uniform(0, 2 * math.pi)
        star = []
        for k in range(10):
            rr = r if k % 2 == 0 else r * 0.62
            star.append((x + math.cos(rot + k * math.pi / 5) * rr, y + math.sin(rot + k * math.pi / 5) * rr))
        d.polygon(sc(star), fill=col + (255,), outline=dark + (255,))
        d.ellipse(sc([(x - 0.5, y - 0.5), (x + 0.5, y + 0.5)]), fill=dark + (255,))
    # a crown, arms folded up, at the end of the first stem
    if seed % 3 != 2:
        ex, ey = stems[0][-1]; ax, ay = stems[0][-2]
        a = math.atan2(ey - ay, ex - ax)
        for k in range(-3, 4):
            b = a + k * 0.14
            tip = (ex + math.cos(b) * 16, ey + math.sin(b) * 16)
            d.line(sc([(ex, ey), tip]), fill=dark + (255,), width=int(2.6 * S))
            d.line(sc([(ex, ey), tip]), fill=col + (255,), width=int(1.6 * S))
            for j in range(1, 5):
                q = (ex + math.cos(b) * 13 * j / 5.0, ey + math.sin(b) * 13 * j / 5.0)
                d.line(sc([q, (q[0] + math.cos(b + 1.2) * 1.6, q[1] + math.sin(b + 1.2) * 1.6)]), fill=dark + (200,), width=max(1, int(0.5 * S)))
        d.ellipse(sc([(ex - 3.4, ey - 3.4), (ex + 3.4, ey + 3.4)]), fill=col + (255,), outline=dark + (255,), width=max(1, int(0.8 * S)))
    return im


for i, L in enumerate('ABC'):
    save(ammonites(4290 + i), 'SmallAmmonites', 'SmallAmmonites' + L)
    save(crinoids(4293 + i), 'CrinoidBeads', 'CrinoidBeads' + L)
print('ok')
