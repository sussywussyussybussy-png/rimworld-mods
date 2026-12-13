# Round 436 of the perfect cesspit: the drowned ballroom's lawns and floor (PitPlaces5.cs, the end of BallroomLayout).
#   LawnDaisies A/B/C     on the park lawn, the grass gone to seed and full of weeds since the last garden party:
#                         clumps of daisies and clover, a few buttercups, the daisies' faces all turned one way
#   DroppedFavours A/B/C  on the ballroom's parquet, things dropped on the last night and never picked up: a lace fan
#                         half open, a long white glove, a dance card on its silk cord with a little pencil, and rose
#                         petals fallen from a corsage, scattered
#   128x128 each, drawn at 4x and brought down.
#   python art_ballroomfloor.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def daisy(d, x, y, r, rnd):
    for k in range(12):
        a = k / 12 * 2 * math.pi + rnd.uniform(-0.1, 0.1)
        px, py = x + math.cos(a) * r * 0.62, y + math.sin(a) * r * 0.62
        d.ellipse(sc([(px - r * 0.42, py - r * 0.18), (px + r * 0.42, py + r * 0.18)]) if abs(math.cos(a)) > 0.7 else sc([(px - r * 0.18, py - r * 0.42), (px + r * 0.18, py + r * 0.42)]), fill=(250, 248, 240, 255))
    for k in range(12):                                     # petal tips blushed pink, as English daisies are
        a = k / 12 * 2 * math.pi
        px, py = x + math.cos(a) * r * 0.95, y + math.sin(a) * r * 0.95
        d.ellipse(sc([(px - r * 0.12, py - r * 0.12), (px + r * 0.12, py + r * 0.12)]), fill=(240, 180, 196, 255))
    d.ellipse(sc([(x - r * 0.34, y - r * 0.34), (x + r * 0.34, y + r * 0.34)]), fill=(246, 196, 40, 255), outline=(180, 130, 20, 255))


def clover(d, x, y, r, rnd):
    a0 = rnd.uniform(0, 2 * math.pi)
    for k in range(3):
        a = a0 + k * 2 * math.pi / 3
        px, py = x + math.cos(a) * r * 0.55, y + math.sin(a) * r * 0.55
        d.ellipse(sc([(px - r * 0.55, py - r * 0.55), (px + r * 0.55, py + r * 0.55)]), fill=(58, 110, 50, 255), outline=(30, 64, 28, 255))
        d.arc(sc([(px - r * 0.3, py - r * 0.3), (px + r * 0.3, py + r * 0.3)]), 0, 360, fill=(150, 196, 140, 200), width=max(1, int(0.5 * S)))


def daisies(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-6, 6), 64 + rnd.uniform(-6, 6)
    blurred(im, lambda dd: dd.ellipse(sc([(cx - 36, cy - 30), (cx + 36, cy + 30)]), fill=(40, 80, 30, 90)), 6)   # the darker tuft of weeds
    d = ImageDraw.Draw(im)
    for _ in range(26):                                     # clover leaves, low
        x, y = cx + rnd.gauss(0, 18), cy + rnd.gauss(0, 15)
        if 12 < x < 116 and 12 < y < 116: clover(d, x, y, rnd.uniform(2.6, 3.8), rnd)
    for _ in range(40):                                     # grass blades
        x, y = cx + rnd.gauss(0, 20), cy + rnd.gauss(0, 17)
        a = rnd.uniform(-0.6, 0.6) - math.pi / 2
        L = rnd.uniform(4, 8)
        d.line(sc([(x, y), (x + math.cos(a) * L, y + math.sin(a) * L)]), fill=rnd.choice([(80, 140, 60, 255), (110, 160, 70, 255)]), width=max(1, int(0.8 * S)))
    fl = []
    for _ in range(rnd.randint(9, 14)):
        for t in range(40):
            x, y = cx + rnd.gauss(0, 17), cy + rnd.gauss(0, 14)
            if 14 < x < 114 and 14 < y < 114 and all(math.hypot(x - a, y - b) > 8 for a, b, _ in fl):
                fl.append((x, y, rnd.random() < 0.22)); break
    for x, y, butter in fl:
        d.ellipse(sc([(x - 3.6 + 0.8, y - 3.6 + 1.2), (x + 3.6 + 0.8, y + 3.6 + 1.2)]), fill=(20, 40, 10, 90))
        if butter:
            for k in range(5):
                a = k / 5 * 2 * math.pi
                px, py = x + math.cos(a) * 1.8, y + math.sin(a) * 1.8
                d.ellipse(sc([(px - 1.9, py - 1.9), (px + 1.9, py + 1.9)]), fill=(250, 214, 30, 255), outline=(190, 150, 10, 255))
            d.ellipse(sc([(x - 1, y - 1), (x + 1, y + 1)]), fill=(200, 170, 40, 255))
        else:
            daisy(d, x, y, rnd.uniform(3.4, 4.4), rnd)
    return im


def fan(im, x, y, a, R, rnd):
    d = ImageDraw.Draw(im)
    spread = rnd.uniform(1.6, 2.3)
    pts = [(x, y)]
    for k in range(21):
        b = a - spread / 2 + spread * k / 20
        pts.append((x + math.cos(b) * R, y + math.sin(b) * R))
    blurred(im, lambda dd: dd.polygon(sc([(px + 1.5, py + 2) for px, py in pts]), fill=(0, 0, 0, 110)), 1.2)
    d = ImageDraw.Draw(im)
    d.polygon(sc(pts), fill=(246, 240, 228, 255), outline=(120, 110, 96, 255))
    for k in range(0, 21, 2):                                # the sticks and the pleats
        b = a - spread / 2 + spread * k / 20
        d.line(sc([(x, y), (x + math.cos(b) * R, y + math.sin(b) * R)]), fill=(196, 186, 170, 255), width=max(1, int(0.6 * S)))
    for rr in (R * 0.55, R * 0.8):                           # the lace: rows of little holes
        for k in range(1, 20, 2):
            b = a - spread / 2 + spread * k / 20
            px, py = x + math.cos(b) * rr, y + math.sin(b) * rr
            d.ellipse(sc([(px - 0.9, py - 0.9), (px + 0.9, py + 0.9)]), fill=(150, 120, 90, 255))
    d.line(sc(pts[1:]), fill=(214, 150, 170, 255), width=max(1, int(1.2 * S)))     # a pink ribbon edge
    d.ellipse(sc([(x - 2, y - 2), (x + 2, y + 2)]), fill=(200, 170, 100, 255), outline=(90, 70, 40, 255))   # the rivet


def glove(im, x, y, a, rnd):
    ca, sa = math.cos(a), math.sin(a)
    def T(u, v): return (x + ca * u - sa * v, y + sa * u + ca * v)
    sleeve = [T(-30, -4.5), T(4, -6), T(4, 6), T(-30, 4.5)]
    hand = [T(4, -6), T(10, -7.5), T(16, -8), T(22, -5), T(24, 0), T(22, 5), T(15, 8), T(8, 7.5), T(4, 6)]
    fingers = [[T(18, -5), T(24, -6.5), T(28, -6)], [T(20, -1.8), T(28, -2.6), T(32, -1.4)], [T(20, 1.8), T(27, 2.8), T(30, 4.4)], [T(18, 4.6), T(23, 6.6), T(25, 8.6)], [T(10, 6.6), T(13, 11), T(17, 13)]]
    blurred(im, lambda dd: [dd.polygon(sc([(px + 1.5, py + 2) for px, py in P]), fill=(0, 0, 0, 110)) for P in (sleeve, hand)], 1.2)
    d = ImageDraw.Draw(im)
    for f in fingers:                                        # soft round fingers, a little curled, the kid gone limp
        ps = spline(f, 5)
        for w, col in ((4.6, (120, 112, 104, 255)), (3.2, (244, 242, 236, 255))):
            d.line(sc(ps), fill=col, width=int(w * S))
            e = ps[-1]
            d.ellipse(sc([(e[0] - w / 2, e[1] - w / 2), (e[0] + w / 2, e[1] + w / 2)]), fill=col)
    d.polygon(sc(sleeve), fill=(244, 242, 236, 255), outline=(120, 112, 104, 255))
    d.polygon(sc(hand), fill=(244, 242, 236, 255), outline=(120, 112, 104, 255))
    for k in range(5):                                       # the wrinkles of the long sleeve, slipped down
        u = -26 + k * 6
        d.line(sc([T(u, -4), T(u + 2, 4)]), fill=(206, 202, 194, 255), width=max(1, int(0.7 * S)))
    for k in range(3): d.ellipse(sc([(T(1, -3 + k * 3)[0] - 0.8, T(1, -3 + k * 3)[1] - 0.8), (T(1, -3 + k * 3)[0] + 0.8, T(1, -3 + k * 3)[1] + 0.8)]), fill=(200, 196, 210, 255))   # pearl buttons


def card(im, x, y, a, rnd):
    ca, sa = math.cos(a), math.sin(a)
    def T(u, v): return (x + ca * u - sa * v, y + sa * u + ca * v)
    P = [T(-8, -11), T(8, -11), T(8, 11), T(-8, 11)]
    blurred(im, lambda dd: dd.polygon(sc([(px + 1.2, py + 1.6) for px, py in P]), fill=(0, 0, 0, 110)), 1)
    d = ImageDraw.Draw(im)
    d.polygon(sc(P), fill=(250, 246, 236, 255), outline=(150, 130, 100, 255))
    d.polygon(sc([T(-6, -9), T(6, -9), T(6, -6), T(-6, -6)]), outline=(200, 160, 80, 255))      # the gilt heading
    for k in range(6):                                       # the dances and the names pencilled against them
        v = -3 + k * 2.4
        d.line(sc([T(-6, v), T(-1, v)]), fill=(140, 130, 120, 255), width=max(1, int(0.5 * S)))
        if rnd.random() < 0.7: d.line(sc([T(0, v), T(rnd.uniform(3, 6), v)]), fill=(70, 70, 90, 255), width=max(1, int(0.5 * S)))
    cord = spline([T(0, -11), T(4, -18), T(12, -20), T(18, -14)], 6)
    d.line(sc(cord), fill=(196, 120, 150, 255), width=max(1, int(0.8 * S)))
    e = cord[-1]
    d.line(sc([e, (e[0] + 6, e[1] + 5)]), fill=(40, 36, 30, 255), width=int(1.4 * S))           # the little pencil
    d.line(sc([e, (e[0] + 1.5, e[1] + 1.25)]), fill=(200, 170, 90, 255), width=int(1.4 * S))
    d.ellipse(sc([(T(0, -11)[0] - 1.5, T(0, -11)[1] - 1.5), (T(0, -11)[0] + 1.5, T(0, -11)[1] + 1.5)]), fill=(196, 120, 150, 255))   # the tassel knot


def petals(im, cx, cy, n, rnd):
    d = ImageDraw.Draw(im)
    for _ in range(n):
        x, y = cx + rnd.gauss(0, 22), cy + rnd.gauss(0, 18)
        if not (8 < x < 120 and 8 < y < 120): continue
        a = rnd.uniform(0, 2 * math.pi); r = rnd.uniform(2, 3.4)
        P = [(x + math.cos(a + b) * r * (1.0 if abs(b) < 1.6 else 0.6), y + math.sin(a + b) * r * (1.0 if abs(b) < 1.6 else 0.6)) for b in [-3, -2, -1, 0, 1, 2]]
        d.polygon(sc([(px + 0.5, py + 0.8) for px, py in P]), fill=(0, 0, 0, 80))
        col = rnd.choice([(196, 40, 60, 255), (220, 70, 90, 255), (170, 30, 50, 255), (236, 180, 190, 255)])
        d.polygon(sc(P), fill=col)
        d.line(sc([P[1], P[4]]), fill=tuple(max(0, c - 40) for c in col[:3]) + (200,), width=max(1, int(0.4 * S)))


def favours(seed, kinds):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-6, 6), 64 + rnd.uniform(-6, 6)
    petals(im, cx, cy, rnd.randint(8, 14), rnd)
    spots = [(cx - 14 + rnd.uniform(-4, 4), cy - 10 + rnd.uniform(-4, 4)), (cx + 14 + rnd.uniform(-4, 4), cy + 12 + rnd.uniform(-4, 4))]
    for k, kind in enumerate(kinds):
        x, y = spots[k] if len(kinds) > 1 else (cx, cy)
        if kind == 'fan': fan(im, x, y + 8, rnd.uniform(-2.2, -0.9), rnd.uniform(22, 27), rnd)
        elif kind == 'glove': glove(im, x, y, rnd.uniform(0, 2 * math.pi), rnd)
        else: card(im, x, y, rnd.uniform(-0.6, 0.6), rnd)
    petals(im, cx, cy, rnd.randint(3, 6), rnd)
    return im


for i, L in enumerate('ABC'):
    save(daisies(4360 + i), 'LawnDaisies', 'LawnDaisies' + L)
save(favours(4363, ['fan', 'card']), 'DroppedFavours', 'DroppedFavoursA')
save(favours(4364, ['glove']), 'DroppedFavours', 'DroppedFavoursB')
save(favours(4365, ['card', 'glove']), 'DroppedFavours', 'DroppedFavoursC')
print('ok')
