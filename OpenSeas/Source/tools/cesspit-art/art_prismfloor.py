# Round 476 of the perfect cesspit: the prism caves' chamber floors (PitPlacesH.cs, the end of PrismLayout).
#   CrystalShards A/B/C   near the clusters in the middle of the big chambers: shards fallen and broken on the floor,
#                         long clear splinters and stubby six-sided points, each throwing a little band of colours
#   SplitGeodes A/B/C     further out on the striped floors: geodes split open, grey rind outside, a hollow lined with
#                         violet and clear points inside, the two halves lying near each other
#   RejectLenses A/B/C    round the lens grinders: lenses spoilt and thrown down, little round glasses, chipped, ground
#                         through, one or two still stuck in their pitch on a blocking tool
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




SPEC = ((255, 90, 90), (255, 170, 60), (250, 236, 90), (110, 220, 110), (90, 160, 255), (170, 110, 240))


def rainbow(im, x, y, a, L):
    # a little band of colours thrown on the floor beside a shard
    lay = new(); o = ImageDraw.Draw(lay)
    for k, col in enumerate(SPEC):
        off = (k - 2.5) * 1.3
        nx, ny = -math.sin(a) * off, math.cos(a) * off
        o.line(sc([(x + nx, y + ny), (x + nx + math.cos(a) * L, y + ny + math.sin(a) * L)]), fill=col + (110,), width=int(1.4 * S))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(0.8 * S)))


def shard(o, rng, x, y, a, L, w):
    # a long six-sided point lying on its side: a lit face, a shadowed face, the tip
    tip = (x + math.cos(a) * L, y + math.sin(a) * L)
    nx, ny = -math.sin(a), math.cos(a)
    base0, base1 = (x + nx * w, y + ny * w), (x - nx * w, y - ny * w)
    sh = (x + math.cos(a) * L * 0.8 + nx * w * 0.9, y + math.sin(a) * L * 0.8 + ny * w * 0.9)
    sh2 = (x + math.cos(a) * L * 0.8 - nx * w * 0.9, y + math.sin(a) * L * 0.8 - ny * w * 0.9)
    o.polygon(sc([base0, sh, tip, sh2, base1]), fill=(200, 220, 236, 220), outline=OL)
    o.polygon(sc([(x, y), (x + math.cos(a) * L * 0.8, y + math.sin(a) * L * 0.8), tip, sh]), fill=(236, 246, 255, 235))
    o.line(sc([(x, y), tip]), fill=(150, 170, 196, 255), width=int(0.6 * S))
    o.polygon(sc([base0, base1, (base1[0] - math.cos(a) * 2, base1[1] - math.sin(a) * 2), (base0[0] - math.cos(a) * 2, base0[1] - math.sin(a) * 2)]), fill=(150, 160, 180, 255), outline=OL)   # the broken end


def shards(i, seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); o = ImageDraw.Draw(lay)
    n = (5, 7, 4)[i]
    spots = []
    for k in range(n):
        x, y = 64 + rng.uniform(-36, 30), 64 + rng.uniform(-36, 34)
        a = rng.uniform(0, 6.28)
        L = rng.uniform(14, 30) if k < 3 else rng.uniform(7, 12)
        spots.append((x, y, a, L))
    for x, y, a, L in spots: rainbow(im, x + math.cos(a + 1.6) * 6, y + math.sin(a + 1.6) * 6, a + 0.3, L * 0.9)
    for x, y, a, L in spots: shard(o, rng, x, y, a, L, L * 0.18 + 1.5)
    for k in range(18):                                                       # glittering crumbs
        x, y = 64 + rng.uniform(-44, 44), 64 + rng.uniform(-44, 44)
        o.polygon(sc([(x - 1, y), (x, y - 1.4), (x + 1, y), (x, y + 1.4)]), fill=(230, 240, 255, 230))
    drop(lay, im, 60)
    return im


def geode(o, rng, cx, cy, r, a):
    rind = wob(cx, cy, r, r * 0.86, rng, 26, 0.1, a)
    o.polygon(sc(rind), fill=(120, 116, 110, 255), outline=OL)
    o.polygon(sc(wob(cx, cy, r * 0.84, r * 0.72, rng, 22, 0.06, a)), fill=(196, 190, 180, 255))      # the white agate band
    hollow = wob(cx, cy, r * 0.68, r * 0.56, rng, 22, 0.08, a)
    o.polygon(sc(hollow), fill=(70, 40, 96, 255))
    for k in range(int(r * 2.2)):                                             # the points, packed close as teeth, pointing in
        t = k / (r * 2.2) * 6.283
        px, py = cx + math.cos(t) * r * 0.62, cy + math.sin(t) * r * 0.5
        rotc = rotp([(px, py)], cx, cy, a)[0]
        dx, dy = cx - rotc[0], cy - rotc[1]
        dl = math.hypot(dx, dy) or 1
        L = rng.uniform(0.25, 0.42) * r
        tip = (rotc[0] + dx / dl * L, rotc[1] + dy / dl * L)
        nx, ny = -dy / dl * 1.4, dx / dl * 1.4
        col = rng.choice(((150, 100, 210), (190, 150, 240), (120, 80, 180), (226, 214, 246)))
        o.polygon(sc([(rotc[0] + nx, rotc[1] + ny), tip, (rotc[0] - nx, rotc[1] - ny)]), fill=col + (255,))
    o.ellipse(sc([(cx - r * 0.12, cy - r * 0.12), (cx + r * 0.12, cy + r * 0.12)]), fill=(40, 20, 60, 255))


def geodes(i, seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); o = ImageDraw.Draw(lay)
    if i == 0:
        geode(o, rng, 46, 60, 22, 0.3); geode(o, rng, 88, 74, 20, 2.0)
    elif i == 1:
        geode(o, rng, 62, 62, 28, 1.0)
        o.polygon(sc(wob(100, 98, 12, 10, rng, 18, 0.15)), fill=(120, 116, 110, 255), outline=OL)     # the other half, face down
    else:
        geode(o, rng, 40, 46, 16, 0.0); geode(o, rng, 74, 58, 15, 1.4); geode(o, rng, 70, 96, 19, 2.6)
    for k in range(10):                                                       # chips of rind
        x, y = 64 + rng.uniform(-44, 44), 64 + rng.uniform(-44, 44)
        o.polygon(sc(wob(x, y, 2, 1.5, rng, 8, 0.2)), fill=(120, 116, 110, 255), outline=OL)
    drop(lay, im, 80)
    return im


def lens(o, rng, x, y, r, kind):
    o.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(196, 216, 220, 200), outline=OL)
    o.ellipse(sc([(x - r * 0.7, y - r * 0.8), (x - r * 0.1, y - r * 0.3)]), fill=(250, 255, 255, 230))    # the shine
    o.arc(sc([(x - r * 0.8, y - r * 0.8), (x + r * 0.8, y + r * 0.8)]), 20, 120, fill=(120, 150, 160, 255), width=int(0.6 * S))
    if kind == 1:                                                             # chipped
        o.polygon(sc([(x + r * 0.6, y - r * 0.8), (x + r * 1.05, y - r * 0.2), (x + r * 0.5, y - r * 0.3)]), fill=(150, 176, 184, 255), outline=(110, 130, 140, 255))
    elif kind == 2:                                                           # ground through
        o.ellipse(sc([(x - r * 0.45, y - r * 0.2), (x + r * 0.45, y + r * 0.2)]), fill=(226, 236, 240, 160), outline=(120, 150, 160, 255))   # a scratch ground right across
    elif kind == 3:                                                           # cracked
        o.line(sc([(x - r * 0.9, y + r * 0.2), (x - r * 0.1, y - r * 0.1), (x + r * 0.8, y + r * 0.5)]), fill=(90, 110, 120, 255), width=int(0.6 * S))


def block(o, rng, cx, cy, n):
    # a blocking tool: a round iron head on a handle, lenses stuck to it in black pitch
    o.polygon(sc([(cx + 8, cy + 2), (cx + 36, cy + 22), (cx + 33, cy + 27), (cx + 5, cy + 8)]), fill=(140, 100, 62, 255), outline=OL)
    o.ellipse(sc([(cx - 15, cy - 15), (cx + 15, cy + 15)]), fill=(30, 26, 24, 255), outline=OL)
    for k in range(n):
        a = k * 6.283 / n
        lens(o, rng, cx + math.cos(a) * 9, cy + math.sin(a) * 9, 4.2, 0)


def rejects(i, seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); o = ImageDraw.Draw(lay)
    if i == 1: block(o, rng, 50, 50, 5)
    for k in range((9, 6, 12)[i]):
        x, y = 64 + rng.uniform(-40, 40), 64 + rng.uniform(-40, 40)
        if i == 1 and (math.hypot(x - 50, y - 50) < 22 or (x > 50 and y > 50 and math.hypot(x - 50, y - 50) < 48)): continue
        lens(o, rng, x, y, rng.uniform(4.5, 7.5), rng.randint(0, 3))
    for k in range(14):                                                       # grinding grit
        x, y = 64 + rng.uniform(-46, 46), 64 + rng.uniform(-46, 46)
        o.ellipse(sc([(x - 0.7, y - 0.7), (x + 0.7, y + 0.7)]), fill=(180, 170, 150, 220))
    drop(lay, im, 70)
    return im


for i, L in enumerate('ABC'):
    save(shards(i, 4760 + i), 'CrystalShards', 'CrystalShards' + L)
    save(geodes(i, 47600 + i), 'SplitGeodes', 'SplitGeodes' + L)
    save(rejects(i, 476000 + i), 'RejectLenses', 'RejectLenses' + L)
