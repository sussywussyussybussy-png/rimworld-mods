# Round 481 of the perfect cesspit: the drowned smithy's yards, fields and green (PitPlaces24.cs, the end of
# SmithyLayout).
#   TyreHoops A/B/C     on the paving by the wheelwright's and the farrier's: iron cart tyres lying where they were
#                       dropped, rusting, and in one the round stone tyring plate they were shrunk on, scorched
#   NettleBeds A/B/C    out in the fields: nettles and docks grown up where the horses were tied, the docks' broad
#                       leaves beside them, as the old wives said
#   QuoitsPitch A/B/C   on the green: a quoits pitch, the iron pin in its square of clay and the horseshoes thrown at
#                       it lying round about, one ringer
#   128x128 each, drawn at 4x and brought down.
#   python art_smithygreen.py "<staged Textures>/OpenSeas/Cesspit/Features"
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



def darker(c, k=40): return tuple(max(0, min(255, v - k)) for v in c[:3]) + (255,)
IRON, RUST = (92, 86, 84), (140, 76, 40)


def tyre(d, rng, x, y, r, a=0.0, squash=0.9):
    # an iron tyre lying flat: a thin ring, rust on it
    pts_o = [(x + math.cos(t) * r, y + math.sin(t) * r * squash) for t in [i * 6.283 / 48 for i in range(49)]]
    pts_o = rotp(pts_o, x, y, a)
    d.line(sc(pts_o), fill=OL, width=int(3.4 * S))
    d.line(sc(pts_o), fill=IRON + (255,), width=int(2.2 * S))
    for k in range(8):
        i = rng.randint(0, 47); px, py = pts_o[i]
        s = rng.uniform(0.8, 1.6)
        d.ellipse(sc([(px - s, py - s), (px + s, py + s)]), fill=RUST + (200,))
    d.line(sc(pts_o[5:16]), fill=(170, 164, 156, 255), width=max(1, int(0.7 * S)))


def tyres(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    plate = rng.random() < 0.45
    if plate:                                                                                # the tyring plate, scorched
        cx, cy = 64 + rng.uniform(-6, 6), 64 + rng.uniform(-6, 6)
        d.ellipse(sc([(cx - 30, cy - 27), (cx + 30, cy + 27)]), fill=(126, 120, 112, 255), outline=OL)
        d.ellipse(sc([(cx - 24, cy - 21), (cx + 24, cy + 21)]), outline=(96, 90, 84, 255), width=int(1.2 * S))
        d.ellipse(sc([(cx - 5, cy - 4.5), (cx + 5, cy + 4.5)]), fill=(40, 36, 34, 255), outline=OL)      # the hole for the hub
        blurred(lay, lambda dd: dd.ellipse(sc([(cx - 28, cy - 25), (cx + 28, cy + 25)]), outline=(40, 30, 26, 150), width=int(6 * S)), 3)   # scorch
        tyre(d, rng, cx + rng.uniform(-3, 3), cy + rng.uniform(-3, 3), 22, rng.uniform(0, 1), 0.9)
    n = rng.randint(1, 2) if plate else rng.randint(3, 4)
    for k in range(n):
        x, y = 64 + rng.uniform(-30, 30), 64 + rng.uniform(-30, 30)
        tyre(d, rng, x, y, rng.uniform(14, 20), rng.uniform(0, 3.14), rng.uniform(0.5, 0.95))
    if not plate and rng.random() < 0.7:                                                     # a spoke or two left with them
        for k in range(2):
            x, y = 64 + rng.uniform(-20, 20), 64 + rng.uniform(-20, 20); a = rng.uniform(0, 3.14)
            p0, p1 = (x - math.cos(a) * 12, y - math.sin(a) * 12), (x + math.cos(a) * 12, y + math.sin(a) * 12)
            d.line(sc([p0, p1]), fill=OL, width=int(3.0 * S)); d.line(sc([p0, p1]), fill=(176, 140, 96, 255), width=int(1.8 * S))
    drop(lay, im, 80)
    return im


def nettle(d, rng, x, y, h):
    # a nettle stem with its leaves in pairs, toothed, seen from above at a slant
    a = rng.uniform(-0.4, 0.4) - 1.57
    top = (x + math.cos(a) * h, y + math.sin(a) * h)
    d.line(sc([(x, y), top]), fill=(60, 84, 40, 255), width=max(1, int(1.0 * S)))
    for k in range(3):
        t = 0.3 + k * 0.3
        px, py = x + (top[0] - x) * t, y + (top[1] - y) * t
        L = 11 - k * 2.2
        for s in (-1, 1):
            b = a + s * (1.0 + k * 0.15) + (k % 2) * 0.6                                    # each pair turned to the last
            tip = (px + math.cos(b) * L, py + math.sin(b) * L)
            leaf = []
            for j in range(9):                                                               # a broad heart, toothed down both edges
                u = j / 8.0
                w = math.sin(u * math.pi) ** 0.8 * L * 0.42 * (1.15 if j % 2 else 0.9)
                leaf.append((px + math.cos(b) * L * u - math.sin(b) * w, py + math.sin(b) * L * u + math.cos(b) * w))
            for j in range(8, -1, -1):
                u = j / 8.0
                w = math.sin(u * math.pi) ** 0.8 * L * 0.42 * (1.15 if j % 2 else 0.9)
                leaf.append((px + math.cos(b) * L * u + math.sin(b) * w, py + math.sin(b) * L * u - math.cos(b) * w))
            col = rng.choice(((70, 110, 50), (60, 96, 44), (84, 124, 58)))
            d.polygon(sc(leaf), fill=col + (255,), outline=(36, 54, 28, 255))
            d.line(sc([(px, py), tip]), fill=(44, 70, 34, 255), width=max(1, int(0.5 * S)))


def dock(d, rng, x, y):
    for k in range(rng.randint(4, 5)):
        a = rng.uniform(0, 6.28); L = rng.uniform(18, 24)
        tip = (x + math.cos(a) * L, y + math.sin(a) * L)
        nx, ny = -math.sin(a) * L * 0.28, math.cos(a) * L * 0.28
        leaf = spline([(x, y), (x + math.cos(a) * L * 0.5 + nx, y + math.sin(a) * L * 0.5 + ny), tip, (x + math.cos(a) * L * 0.5 - nx, y + math.sin(a) * L * 0.5 - ny), (x, y)], 6)
        d.polygon(sc(leaf), fill=(96, 120, 56, 255), outline=(44, 58, 30, 255))
        d.line(sc([(x, y), tip]), fill=(150, 70, 50, 255), width=max(1, int(0.8 * S)))          # the red midrib


def nettles(seed):
    rng = random.Random(seed)
    im = new()
    blurred(im, lambda dd: dd.ellipse(sc([(24, 34), (104, 98)]), fill=(70, 80, 46, 90)), 8)
    lay = new(); d = ImageDraw.Draw(lay)
    if rng.random() < 0.8: dock(d, rng, 64 + rng.uniform(-26, 26), 64 + rng.uniform(-20, 20))
    stems = sorted([(64 + rng.gauss(0, 18), 70 + rng.gauss(0, 14)) for k in range(rng.randint(6, 8))], key=lambda q: q[1])
    for x, y in stems: nettle(d, rng, x, y, rng.uniform(18, 26))
    drop(lay, im, 70)
    return im


def quoits(seed):
    rng = random.Random(seed)
    im = new()
    cx, cy = 64 + rng.uniform(-6, 6), 64 + rng.uniform(-6, 6)
    lay = new(); d = ImageDraw.Draw(lay)
    d.rectangle(sc([(cx - 16, cy - 16), (cx + 16, cy + 16)]), fill=(150, 100, 70, 255), outline=(90, 60, 40, 255))   # the clay bed
    for k in range(30):
        x, y = cx + rng.uniform(-15, 15), cy + rng.uniform(-15, 15)
        d.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=(120, 80, 56, 255))
    d.ellipse(sc([(cx - 2.6, cy - 2.6), (cx + 2.6, cy + 2.6)]), fill=(70, 66, 64, 255), outline=OL)             # the pin
    d.ellipse(sc([(cx - 1.2, cy - 1.6), (cx + 0.4, cy - 0.2)]), fill=(170, 164, 156, 255))
    shoes = [(cx + rng.uniform(-28, 28), cy + rng.uniform(-28, 28)) for k in range(rng.randint(2, 3))]
    if rng.random() < 0.7: shoes.append((cx, cy))                                            # a ringer
    for x, y in shoes:
        a = rng.uniform(0, 6.28); R, w = 9, 3
        o = [(x + math.cos(a + t) * R, y + math.sin(a + t) * R) for t in [math.radians(30 + i * 10) for i in range(31)]]
        i_ = [(x + math.cos(a + t) * (R - w), y + math.sin(a + t) * (R - w)) for t in [math.radians(30 + i * 10) for i in range(31)]]
        d.polygon(sc(o + i_[::-1]), fill=(100, 96, 96, 255), outline=OL)
        d.line(sc(o[6:16]), fill=(170, 166, 160, 255), width=max(1, int(0.6 * S)))
    drop(lay, im, 70)
    return im


for n, sd in zip('ABC', (4811, 4812, 4813)):
    save(tyres(sd), 'TyreHoops', 'TyreHoops' + n)
    save(nettles(sd + 10), 'NettleBeds', 'NettleBeds' + n)
    save(quoits(sd + 20), 'QuoitsPitch', 'QuoitsPitch' + n)
print('ok')
