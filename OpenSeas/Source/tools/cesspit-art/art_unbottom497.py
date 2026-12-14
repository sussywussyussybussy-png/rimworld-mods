# Round 497 of the perfect cesspit: the unbottom (PitPlacesH.cs, the end of UnbottomLayout).
#   SinkRipples A/B/C   round the hole: ripples in grey silt, arc inside arc, all bunched towards one side, as if
#                       drawn downhill towards something off the edge of the tile
#   EndingTracks A/B/C  out on the slabs: a line of bare footprints in pale grit, walking in from one edge to the
#                       middle, where the last two stand side by side, and stop
#   128x128 each, drawn at 4x and brought down.
#   python art_unbottom497.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


SILT, CREST, TROUGH = (120, 116, 108, 120), (170, 166, 154, 200), (52, 50, 48, 170)


def ripples(seed):
    rng = random.Random(seed)
    im = new()
    a = rng.uniform(0, 6.283)
    fx, fy = 64 + math.cos(a) * 78, 64 + math.sin(a) * 78                                 # the sink, off the tile
    blurred(im, lambda d: d.polygon(sc(wob(64, 64, 46, 44, rng, 30, 0.1)), fill=SILT), 5)    # the patch of silt
    lay = new(); d = ImageDraw.Draw(lay)
    mask = new(); ImageDraw.Draw(mask).polygon(sc(wob(64, 64, 44, 42, rng, 30, 0.1)), fill=(255, 255, 255, 255))
    base = math.hypot(64 - fx, 64 - fy)
    r = base - 46
    while r < base + 46:
        pts = []
        span = 1.3
        for k in range(41):
            t = a + math.pi + (k / 40 - 0.5) * span
            rr = r + math.sin(k * 0.16 + r) * 1.1
            pts.append((fx + math.cos(t) * rr, fy + math.sin(t) * rr))
        d.line(sc(pts), fill=TROUGH, width=int(1.6 * S))
        d.line(sc([(x - math.cos(a) * 1.4, y - math.sin(a) * 1.4) for x, y in pts]), fill=CREST, width=int(1.2 * S))
        r += 4.6 + (r - base + 46) * 0.05                                                    # bunched nearer the sink
    lay = ImageChops.multiply(lay, mask)
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(1.2)))
    return im


def foot(d, x, y, a, left, s=1.0):
    side = -1 if left else 1                                                                  # v > 0 is the outer edge
    def P(u, v):
        v = v * side
        return (x + math.cos(a) * u * s - math.sin(a) * v * s, y + math.sin(a) * u * s + math.cos(a) * v * s)
    INK = (26, 24, 22, 220)
    def blob(u, v, ru, rv, n=16):
        return [P(u + math.cos(t * 6.283 / n) * ru, v + math.sin(t * 6.283 / n) * rv) for t in range(n)]
    d.polygon(sc(blob(-4.2, 0.2, 2.4, 2.0)), fill=INK)                                       # the heel
    d.polygon(sc(blob(2.4, 0.0, 2.2, 2.6)), fill=INK)                                        # the ball
    d.polygon(sc([P(-4.2, 0.6), P(-4.2, 2.2), P(2.4, 2.6), P(2.4, 0.6)]), fill=INK)          # the outer edge, no arch
    d.polygon(sc([P(-4.0, 0.6), P(-1.0, 1.1), P(1.5, -0.2), P(2.4, 0.6)]), fill=INK)
    for u, v, r in [(5.6, -2.0, 1.0), (5.9, -0.4, 0.75), (5.7, 0.9, 0.68), (5.3, 2.0, 0.6), (4.6, 2.9, 0.52)]:
        d.polygon(sc(blob(u, v, r, r, 10)), fill=INK)


def tracks(seed):
    rng = random.Random(seed)
    im = new()
    blurred(im, lambda d: d.polygon(sc(wob(64, 64, 52, 40, rng, 30, 0.14, rng.uniform(0, 3))), fill=(150, 146, 134, 70)), 6)
    a = rng.uniform(0, 6.283)
    lay = new(); d = ImageDraw.Draw(lay)
    for k, back in enumerate([56, 42, 29, 16]):                                              # walking in, a little wandering
        left = k % 2 == 0
        w = 2.6 if left else -2.6
        x = 64 - math.cos(a) * back - math.sin(a) * w + math.sin(k * 1.3 + seed) * 0.8
        y = 64 - math.sin(a) * back + math.cos(a) * w + math.cos(k * 1.1 + seed) * 0.8
        foot(d, x, y, a + rng.uniform(-0.12, 0.12), left, 1.0)
    for left in (True, False):                                                                # the last two, side by side
        w = 3.4 if left else -3.4
        foot(d, 64 - math.sin(a) * w, 64 + math.cos(a) * w, a, left, 1.0)
    rim = lay.filter(ImageFilter.MaxFilter(5))                                                # the grit pushed up round each print
    r, g, b, al = rim.split()
    rim = Image.merge('RGBA', (r.point(lambda v: 196), g.point(lambda v: 190), b.point(lambda v: 176), al.point(lambda v: v * 0.55)))
    im.alpha_composite(rim.filter(ImageFilter.GaussianBlur(1.0)))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(0.6)))
    return im


for i, n in enumerate('ABC'):
    save(ripples(4970 + i), 'SinkRipples', 'SinkRipples' + n)
    save(tracks(4980 + i), 'EndingTracks', 'EndingTracks' + n)
print('ok')
