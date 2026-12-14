# Round 486 of the perfect cesspit: the pearl beds (PitPlacesH.cs, the end of PearlLayout).
#   PearlOfferings A/B/C   round the hole: a ring of seed pearls pressed into the sand, pale, a few gone dull, a
#                          little hollow of shadow round each, now and then a second ring inside or a pearl rolled off
#   OysterSpat A/B/C       in the beds' gaps: old shells, white and worn, crowded with young oysters, grey and frilled,
#                          a thumbnail each
#   128x128 each, drawn at 4x and brought down.
#   python art_pearlbeds486.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops
def darker(c, k=40): return tuple(max(0, min(255, v - k)) for v in c[:3]) + (255,)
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




PEARL, PEARLL, PEARLD = (238, 232, 226), (255, 252, 248), (196, 186, 182)
SHELL, SHELLD = (226, 220, 206), (168, 160, 146)
SPAT, SPATL, SPATD = (120, 128, 132), (196, 204, 206), (84, 80, 76)


def pearl(d, x, y, r, dull, rng):
    d.ellipse(sc([(x - r * 1.15, y - r * 0.6), (x + r * 1.15, y + r * 1.3)]), fill=(90, 80, 64, 70))       # its hollow
    base = PEARLD if dull else PEARL
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=base + (255,), outline=OL, width=max(1, int(0.8 * S)))
    tint = rng.choice([(255, 230, 236), (230, 244, 255), (240, 255, 236)])
    d.ellipse(sc([(x - r * 0.7, y - r * 0.2), (x + r * 0.5, y + r * 0.8)]), fill=tint + (120,))
    if not dull: d.ellipse(sc([(x - r * 0.55, y - r * 0.6), (x - r * 0.05, y - r * 0.15)]), fill=PEARLL + (255,))


def offering(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    rings = [(64 + rng.uniform(-4, 4), 64 + rng.uniform(-4, 4), rng.uniform(30, 40))]
    if rng.random() < 0.5: rings.append((rings[0][0], rings[0][1], rings[0][2] * 0.55))
    old = rng.random() < 0.4
    for cx, cy, R in rings:
        n = int(R * 0.62)
        a0 = rng.uniform(0, 6.283)
        for k in range(n):
            if rng.random() < 0.07: continue                                                     # one taken by the current
            a = a0 + k * 6.283 / n
            x, y = cx + math.cos(a) * R + rng.uniform(-0.8, 0.8), cy + math.sin(a) * R * 0.86 + rng.uniform(-0.8, 0.8)
            pearl(d, x, y, rng.uniform(2.6, 3.6), old or rng.random() < 0.15, rng)
    for k in range(rng.randint(0, 2)):                                                           # rolled off
        a = rng.uniform(0, 6.283); R = rings[0][2] + rng.uniform(5, 12)
        pearl(d, 64 + math.cos(a) * R, 64 + math.sin(a) * R * 0.86, rng.uniform(2.4, 3.2), True, rng)
    im.alpha_composite(lay)
    return im


def spatclump(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    shells = []
    for k in range(rng.randint(2, 4)):
        shells.append((64 + rng.uniform(-26, 26), 64 + rng.uniform(-22, 22), rng.uniform(22, 30), rng.uniform(0, 6.283)))
    for x, y, L, a in shells:                                                                    # the old shell, worn white
        poly = []
        for k in range(20):
            t = k / 20 * 6.283
            rr = L * (0.55 + 0.45 * abs(math.cos(t / 2))) * (1 + 0.06 * math.sin(5 * t))
            u, v = math.cos(t) * rr * 0.75, math.sin(t) * rr * 0.62
            poly.append((x + u * math.cos(a) - v * math.sin(a), y + u * math.sin(a) + v * math.cos(a)))
        d.polygon(sc(poly), fill=SHELL + (255,), outline=OL)
        d.line(sc(poly + [poly[0]]), fill=OL, width=int(1.1 * S))
        for k in range(4):
            d.arc(sc([(x - L * (0.5 - k * 0.1), y - L * (0.4 - k * 0.08)), (x + L * (0.5 - k * 0.1), y + L * (0.4 - k * 0.08))]), 200, 330, fill=SHELLD + (255,), width=max(1, int(0.8 * S)))
    for x, y, L, a in shells:                                                                    # the spat crowded on it
        for k in range(rng.randint(6, 9)):
            sx, sy = x + rng.uniform(-L * 0.55, L * 0.55), y + rng.uniform(-L * 0.45, L * 0.45)
            r = rng.uniform(3.6, 5.4); ang = rng.uniform(0, 6.283)
            pts = []
            for j in range(24):                                                                  # a teardrop, frilled at the wide end
                t = j / 24 * 6.283
                rr = r * (0.45 + 0.55 * (1 + math.cos(t)) / 2) * (1 + (0.12 * math.sin(9 * t) if math.cos(t) > 0 else 0))
                u, v = math.cos(t) * rr * 1.2, math.sin(t) * rr * 0.75
                pts.append((sx + u * math.cos(ang) - v * math.sin(ang), sy + u * math.sin(ang) + v * math.cos(ang)))
            d.polygon(sc(pts), fill=SPAT + (255,)); d.line(sc(pts + [pts[0]]), fill=OL, width=max(1, int(0.9 * S)))
            d.arc(sc([(sx - r * 0.7, sy - r * 0.6), (sx + r * 0.3, sy + r * 0.3)]), 190, 290, fill=SPATL + (255,), width=max(1, int(0.8 * S)))
    drop(lay, im, 60)
    return im


for n, sd in zip('ABC', (4861, 4862, 4863)):
    save(offering(sd), 'PearlOfferings', 'PearlOfferings' + n)
    save(spatclump(sd + 10), 'OysterSpat', 'OysterSpat' + n)
print('ok')
