# Round 466 of the perfect cesspit: the menagerie's way in, its east lane and its ring (PitPlaces2.cs, the end of
# MenagerieLayout).
#   Handbills A/B/C  on the way in, south of the common: the show's handbills dropped by the crowd coming in, cream,
#                    yellow and pink paper printed in red and black with a lion or an elephant, curled, one trodden
#   MuckHeaps A/B/C  in the lane east of the tethering line: what was forked out from under the tethered beasts, a heap
#                    of dung and soiled straw, the fork's marks in it and a fly or two
#   Spangles A/B/C   in the ring, round the middle: spangles shaken off the riders' costumes, gold and silver and
#                    magenta and teal discs in the sawdust, and now and then a torn length of braid still sewn with them
#   128x128 each, drawn at 4x and brought down.
#   python art_menageriefloor.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def ell(cx, cy, rx, ry, n=24): return [(cx + math.cos(k * 6.283 / n) * rx, cy + math.sin(k * 6.283 / n) * ry) for k in range(n)]


PAPERS = [(236, 226, 196), (240, 214, 110), (236, 170, 170), (220, 214, 200)]


def bill(o, rng, cx, cy, w, h, a, paper, trod):
    def R(pts): return rotp(pts, cx, cy, a)
    curl = rng.uniform(2, 5)
    body = [(cx - w / 2, cy - h / 2), (cx + w / 2, cy - h / 2), (cx + w / 2, cy + h / 2 - curl), (cx + w / 2 - curl, cy + h / 2), (cx - w / 2, cy + h / 2)]
    o.polygon(sc(R(body)), fill=paper + (255,), outline=OL)
    o.polygon(sc(R([(cx + w / 2, cy + h / 2 - curl), (cx + w / 2 - curl * 1.4, cy + h / 2 - curl * 1.2), (cx + w / 2 - curl, cy + h / 2)])), fill=tuple(int(c * 0.8) for c in paper) + (255,), outline=OL)
    ink = (170, 40, 34, 255) if rng.random() < 0.6 else (40, 34, 30, 255)
    o.polygon(sc(R([(cx - w * 0.4, cy - h * 0.42), (cx + w * 0.4, cy - h * 0.42), (cx + w * 0.4, cy - h * 0.28), (cx - w * 0.4, cy - h * 0.28)])), fill=ink)   # the headline
    if rng.random() < 0.5:                                                   # a lion, roughly
        o.polygon(sc(R(ell(cx - w * 0.1, cy - h * 0.06, w * 0.12, h * 0.12))), fill=(40, 34, 30, 255))
        o.polygon(sc(R([(cx - w * 0.02, cy - h * 0.06), (cx + w * 0.3, cy - h * 0.08), (cx + w * 0.3, cy + h * 0.06), (cx - w * 0.02, cy + h * 0.06)])), fill=(40, 34, 30, 255))
    else:                                                                    # an elephant
        o.polygon(sc(R(ell(cx - w * 0.04, cy - h * 0.04, w * 0.22, h * 0.12))), fill=(40, 34, 30, 255))
        o.line(sc(R([(cx - w * 0.24, cy - h * 0.06), (cx - w * 0.34, cy + h * 0.1)])), fill=(40, 34, 30, 255), width=int(1.6 * S))
    for k in range(3):                                                       # the small print
        y = cy + h * (0.16 + k * 0.09)
        o.line(sc(R([(cx - w * 0.38, y), (cx + w * (0.38 - k * 0.1), y)])), fill=ink[:3] + (200,), width=max(1, int(0.9 * S)))
    if trod:                                                                 # a muddy boot across it
        for k in range(5):
            y = cy - h * 0.3 + k * h * 0.14
            o.line(sc(R([(cx - w * 0.2, y), (cx + w * 0.16, y + 1)])), fill=(96, 74, 50, 170), width=int(1.4 * S))


def handbills(i, seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); o = ImageDraw.Draw(lay)
    n = (2, 3, 3)[i]
    spots = [(rng.uniform(36, 92), rng.uniform(36, 92)) for _ in range(n)]
    for k, (x, y) in enumerate(spots):
        bill(o, rng, x, y, rng.uniform(22, 28), rng.uniform(30, 36), rng.uniform(-1, 1), rng.choice(PAPERS), k == 0)
    drop(lay, im, 80)
    return im


def muck(seed):
    rng = random.Random(seed)
    im = new()
    cx, cy = 64 + rng.uniform(-6, 6), 66 + rng.uniform(-6, 6)
    shadow(im, cx, cy, 34, 22, 90)
    lay = new(); o = ImageDraw.Draw(lay)
    o.polygon(sc(wob(cx, cy, 34, 22, rng, w=0.14)), fill=(88, 64, 38, 255))
    o.polygon(sc(wob(cx - 4, cy - 5, 24, 14, rng, w=0.16)), fill=(110, 82, 48, 255))
    o.polygon(sc(wob(cx - 6, cy - 9, 12, 7, rng, w=0.2)), fill=(126, 96, 58, 255))
    for k in range(5):                                                       # the dung in it, round and dark
        x, y = cx + rng.uniform(-24, 24), cy + rng.uniform(-14, 12)
        r = rng.uniform(4, 6.5)
        o.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=(62, 46, 28, 255), outline=(40, 30, 18, 255))
        o.ellipse(sc([(x - r * 0.5, y - r * 0.6), (x, y - r * 0.2)]), fill=(92, 70, 44, 255))
    for k in range(70):                                                      # soiled straw
        x, y = cx + rng.uniform(-34, 34), cy + rng.uniform(-22, 20)
        if ((x - cx) / 36) ** 2 + ((y - cy) / 24) ** 2 > 1.1: continue
        a = rng.uniform(0, 3.14); L = rng.uniform(4, 9)
        c = rng.choice(((214, 186, 100), (196, 164, 84), (160, 130, 70), (230, 206, 126)))
        o.line(sc([(x, y), (x + math.cos(a) * L, y + math.sin(a) * L)]), fill=c + (255,), width=max(1, int(1.0 * S)))
    fx = cx + rng.uniform(-8, 8)                                             # the fork's marks
    for t in range(4):
        x = fx - 6 + t * 4
        o.line(sc([(x, cy - 16), (x + 2, cy - 4)]), fill=(64, 46, 26, 255), width=max(1, int(1.2 * S)))
    drop(lay, im, 60)
    o = ImageDraw.Draw(im)
    for k in range(rng.randint(1, 3)):                                       # a fly or two
        x, y = cx + rng.uniform(-30, 30), cy - 22 + rng.uniform(-8, 4)
        o.ellipse(sc([(x - 1.3, y - 1), (x + 1.3, y + 1)]), fill=(20, 22, 24, 255))
        o.ellipse(sc([(x - 2.4, y - 2.2), (x - 0.4, y - 0.6)]), fill=(220, 230, 240, 150))
        o.ellipse(sc([(x + 0.4, y - 2.2), (x + 2.4, y - 0.6)]), fill=(220, 230, 240, 150))
    return im


SPANG = [((232, 190, 70), (255, 240, 170)), ((200, 204, 214), (255, 255, 255)), ((206, 50, 140), (255, 160, 220)), ((40, 170, 170), (170, 250, 240))]


def spangle(o, x, y, r, col, hi):
    o.ellipse(sc([(x - r - 0.5, y - r * 0.8 - 0.5), (x + r + 0.5, y + r * 0.8 + 0.5)]), fill=OL)
    o.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=col + (255,))
    o.ellipse(sc([(x - r * 0.55, y - r * 0.6), (x - r * 0.05, y - r * 0.15)]), fill=hi + (255,))
    o.ellipse(sc([(x - 0.5, y - 0.4), (x + 0.5, y + 0.4)]), fill=OL)


def spangles(i, seed):
    rng = random.Random(seed)
    im = new()
    glint = new()
    lay = new(); o = ImageDraw.Draw(lay)
    if i == 1:                                                               # a torn length of braid, still sewn
        pts = spline([(24, 84), (50, 70), (76, 78), (100, 62)], 8)
        top, bot = [], []
        for k in range(len(pts)):
            x0, y0 = pts[max(0, k - 1)]; x1, y1 = pts[min(len(pts) - 1, k + 1)]
            a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a) * 3.4, math.cos(a) * 3.4
            top.append((pts[k][0] - nx, pts[k][1] - ny)); bot.append((pts[k][0] + nx, pts[k][1] + ny))
        o.polygon(sc(top + bot[::-1]), fill=(150, 30, 60, 255), outline=OL)
        col, hi = SPANG[0]
        for k in range(0, len(pts), 3): spangle(o, pts[k][0], pts[k][1], 2.6, col, hi)
    for k in range(rng.randint(14, 22)):
        x, y = rng.uniform(22, 106), rng.uniform(22, 106)
        if math.hypot(x - 64, y - 64) > 44: continue
        col, hi = rng.choice(SPANG)
        r = rng.uniform(2.0, 3.2)
        spangle(o, x, y, r, col, hi)
        if rng.random() < 0.3: ImageDraw.Draw(glint).ellipse(sc([(x - 4, y - 4), (x + 4, y + 4)]), fill=hi + (120,))
    drop(lay, im, 50)
    im.alpha_composite(glint.filter(ImageFilter.GaussianBlur(2 * S)))
    return im


for i, L in enumerate('ABC'):
    save(handbills(i, 4660 + i), 'Handbills', 'Handbills' + L)
    save(muck(46600 + i), 'MuckHeaps', 'MuckHeaps' + L)
    save(spangles(i, 466000 + i), 'Spangles', 'Spangles' + L)
