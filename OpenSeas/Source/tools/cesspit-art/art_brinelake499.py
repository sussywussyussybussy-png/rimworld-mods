# Round 499 of the perfect cesspit: the brine lake (PitPlacesH.cs, the end of BrineLakeLayout).
#   JettyCreels A/B/C     on the jetty's boards: two or three round wicker creels, a funnel in one end, the netting
#                         stiff and white with salt, a pink shrimp or two pickled inside, a coil of cord
#   CystWindrows A/B/C    on the sand above the shore: long wavering lines of rust-brown brine shrimp eggs, grainy
#   DustDevilScars A/B/C  out on the far pan: spiral scuffs in the salt, round and round and in to a point
#   128x128 each, drawn at 4x and brought down.
#   python art_brinelake499.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops
ROOT = sys.argv[1]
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




def darker(c, k): return (max(0, c[0] - k), max(0, c[1] - k), max(0, c[2] - k), c[3])


WICK, WICKD, SALT, PINK, CORD = (176, 140, 90, 255), (120, 92, 56, 255), (240, 238, 230, 255), (240, 140, 150, 255), (200, 180, 140, 255)


def creel(lay, rng, cx, cy, a):
    d = ImageDraw.Draw(lay)
    L, Rr = rng.uniform(13, 16), rng.uniform(8, 9.5)
    sup = []
    for k in range(48):                                                                       # a squat barrel, round-ended
        t = k / 48 * 6.283
        c_, s_ = math.cos(t), math.sin(t)
        sup.append((cx + (L + 2) * math.copysign(abs(c_) ** 0.6, c_), cy + Rr * math.copysign(abs(s_) ** 0.8, s_)))
    body = rotp(sup, cx, cy, a)
    d.polygon(sc(body), fill=WICK, outline=OL)
    for k in range(-4, 5):                                                                    # the hoops
        x = cx + k * L / 4.6
        d.line(sc(rotp([(x, cy - Rr + 0.5), (x + 1.2, cy + Rr - 0.5)], cx, cy, a)), fill=WICKD, width=int(1.1 * S))
    for k in range(-2, 3):                                                                    # the long withies
        y = cy + k * Rr / 2.8
        d.line(sc(rotp([(cx - L, y), (cx + L, y)], cx, cy, a)), fill=darker(WICK, 20), width=int(0.6 * S))
    fx, fy = rotp([(cx + L + 1, cy)], cx, cy, a)[0]                                           # the funnel mouth
    d.ellipse(sc([(fx - 4.5, fy - 4.5), (fx + 4.5, fy + 4.5)]), fill=(70, 56, 40, 255), outline=OL)
    d.ellipse(sc([(fx - 2, fy - 2), (fx + 2, fy + 2)]), fill=(30, 24, 20, 255))
    for k in range(rng.randint(1, 2)):                                                         # a shrimp inside, pickled
        sx, sy = rotp([(cx + rng.uniform(-L * 0.5, L * 0.4), cy + rng.uniform(-3, 3))], cx, cy, a)[0]
        d.arc(sc([(sx - 3, sy - 2), (sx + 3, sy + 3)]), 180, 360, fill=PINK, width=int(1.6 * S))
    g = Image.new('RGBA', lay.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(g)                     # the salt on the netting
    rr = random.Random(rng.random())
    for k in range(70):
        x, y = rotp([(cx + rr.uniform(-L, L), cy + rr.uniform(-Rr, Rr))], cx, cy, a)[0]
        r = rr.uniform(0.4, 1.1)
        gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=SALT[:3] + (int(rr.uniform(110, 220)),))
    m = Image.new('L', lay.size, 0); ImageDraw.Draw(m).polygon(sc(body), fill=255)
    g.putalpha(ImageChops.multiply(g.split()[3], m))
    lay.alpha_composite(g)


def creels(seed):
    rng = random.Random(seed)
    im = new(); lay = new()
    a = rng.uniform(0, 6.283)
    for k in range(rng.randint(2, 3)):                                                        # stacked side by side
        off = (k - 1) * 21
        cx, cy = 64 - math.sin(a) * off + rng.uniform(-2, 2), 64 + math.cos(a) * off + rng.uniform(-2, 2)
        creel(lay, rng, cx, cy, a + rng.uniform(-0.15, 0.15))
    d = ImageDraw.Draw(lay)
    cx, cy = 64 + math.cos(a + 1.2) * 36, 64 + math.sin(a + 1.2) * 36                          # a coil of cord
    for k in range(4):
        r = 7 - k * 1.4
        d.ellipse(sc([(cx - r, cy - r * 0.8), (cx + r, cy + r * 0.8)]), outline=CORD, width=int(1.3 * S))
    drop(lay, im, 90)
    return im


def windrows(seed):
    rng = random.Random(seed)
    im = new()
    a = rng.uniform(0, 6.283)
    for k in range(rng.randint(2, 3)):
        off = (k - 1) * rng.uniform(14, 20)
        pts = []
        for t in range(13):
            u = -52 + t * 104 / 12
            v = off + math.sin(t * 0.7 + k * 2 + seed) * 5
            pts.append((64 + math.cos(a) * u - math.sin(a) * v, 64 + math.sin(a) * u + math.cos(a) * v))
        pts = spline(pts, 6)
        w0 = rng.uniform(2, 3); w1 = rng.uniform(4, 6)
        blurred(im, lambda d: d.polygon(sc(ribbon(pts, w0, w1)), fill=(150, 80, 40, 170)), 1.5)
        lay = new(); d = ImageDraw.Draw(lay)
        for i in range(0, len(pts), 1):                                                       # the grains, the eggs
            x, y = pts[i]
            for j in range(4):
                gx, gy = x + rng.uniform(-3, 3), y + rng.uniform(-3, 3)
                r = rng.uniform(0.4, 0.9)
                d.ellipse(sc([(gx - r, gy - r), (gx + r, gy + r)]), fill=rng.choice([(176, 96, 46, 255), (120, 62, 30, 255), (200, 120, 60, 255)]))
        im.alpha_composite(lay)
    return im


def scars(seed):
    rng = random.Random(seed)
    im = new()
    cx, cy = 64 + rng.uniform(-6, 6), 64 + rng.uniform(-6, 6)
    turn = 1 if rng.random() < 0.5 else -1
    lay = new(); d = ImageDraw.Draw(lay)
    for arm in range(3):
        a0 = arm * 2.094 + rng.uniform(-0.2, 0.2)
        pts = []
        for t in range(60):
            f = t / 59
            r = 4 + f * 50
            a = a0 + turn * f * 4.2
            pts.append((cx + math.cos(a) * r, cy + math.sin(a) * r * 0.9))
        for i in range(len(pts) - 1):
            w = 0.8 + 2.4 * (i / len(pts))
            al = int(150 * (1 - i / len(pts)) + 40)
            d.line(sc([pts[i], pts[i + 1]]), fill=(110, 104, 94, al), width=int(w * S))
            x, y = pts[i]
            d.line(sc([(x + 1.2, y + 1.2), (pts[i + 1][0] + 1.2, pts[i + 1][1] + 1.2)]), fill=(250, 248, 240, al // 2), width=int(w * 0.6 * S))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(0.8 * S)))
    lay = new(); d = ImageDraw.Draw(lay)
    for k in range(30):                                                                       # the grit thrown out at the edge
        t = rng.uniform(0, 6.283); r = rng.uniform(40, 56)
        x, y = cx + math.cos(t) * r, cy + math.sin(t) * r * 0.9
        rr = rng.uniform(0.4, 1.0)
        d.ellipse(sc([(x - rr, y - rr), (x + rr, y + rr)]), fill=(130, 124, 112, 160))
    im.alpha_composite(lay)
    return im


for i, n in enumerate('ABC'):
    save(creels(4990 + i), 'JettyCreels', 'JettyCreels' + n)
    save(windrows(4995 + i), 'CystWindrows', 'CystWindrows' + n)
    save(scars(4999 + i), 'DustDevilScars', 'DustDevilScars' + n)
print('ok')
