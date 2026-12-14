# Round 469 of the perfect cesspit: the drowned mill's dry millpond, its leat and the miller's garden (PitPlacesD.cs,
# the end of MillLayout).
#   PondMussels A/B/C  on the bed of the dry millpond: swan mussels left when the pond went, on a plate of cracked
#                      grey mud; dark olive shells with their growth rings, some gaping and pearly inside
#   EelTraps A/B/C     in the dry leat: the miller's wicker eel traps, long tapering willow baskets with the hoops round
#                      them and the funnel mouth at the wide end, left where they were set, a bit of rope on one
#   GoneToSeed A/B/C   in the miller's garden: the cabbages and the leeks gone to seed, blue-green rosettes sending up
#                      sprays of yellow flower, leek heads like grey-mauve balls on stalks fallen over the rows
#   128x128 each, drawn at 4x and brought down.
#   python art_millpond.py "<staged Textures>/OpenSeas/Cesspit/Features"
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




def mussel(o, rng, cx, cy, L, a, gape):
    def R(pts): return rotp(pts, cx, cy, a)
    shell = lambda f: [(cx + math.cos(t) * L * f * (1.0 if math.cos(t) > 0 else 0.8), cy + math.sin(t) * L * 0.42 * f) for t in [k * 6.283 / 30 for k in range(30)]]
    base = rng.choice(((62, 60, 34), (54, 52, 30), (74, 66, 36)))
    if gape:                                                                  # a gaping pair hinged at one end: the pearly inside of the open valve
        hx, hy = cx - L * 0.8, cy
        shut = rotp(shell(1.0), hx, hy, -0.32)
        o.polygon(sc(R(shut)), fill=base + (255,), outline=OL)
        openv = rotp(shell(1.0), hx, hy, 0.38)
        o.polygon(sc(R(openv)), fill=lerp(base, (0, 0, 0), 0.2) + (255,), outline=OL)
        mx = sum(p[0] for p in openv) / len(openv); my = sum(p[1] for p in openv) / len(openv)
        inner = [(mx + (x - mx) * 0.78, my + (y - my) * 0.7) for x, y in openv]
        o.polygon(sc(R(inner)), fill=(206, 208, 220, 255))
        o.polygon(sc(R([(mx + (x - mx) * 0.5, my + (y - my) * 0.4 - 1) for x, y in openv])), fill=(234, 222, 230, 255))
    else:
        o.polygon(sc(R(shell(1.0))), fill=base + (255,), outline=OL)
        for f in (0.82, 0.62, 0.42):                                          # the growth rings
            ring = [(x - L * (1 - f) * 0.5, y) for x, y in shell(f)]
            o.line(sc(R(ring + [ring[0]])), fill=lerp(base, (120, 110, 70), 0.5) + (255,), width=int(0.6 * S))
        o.line(sc(R([(cx - L * 0.5, cy - L * 0.3), (cx + L * 0.4, cy - L * 0.32)])), fill=(150, 140, 96, 200), width=int(0.8 * S))


def mud(im, rng, cx, cy, rx, ry):
    lay = new(); o = ImageDraw.Draw(lay)
    pts = wob(cx, cy, rx, ry, rng, 30, 0.14)
    o.polygon(sc(pts), fill=(150, 142, 124, 190))
    for k in range(9):                                                        # the cracks
        x, y = cx + rng.uniform(-rx, rx) * 0.8, cy + rng.uniform(-ry, ry) * 0.8
        path = [(x, y)]
        for j in range(4):
            a = rng.uniform(0, 6.28); x += math.cos(a) * 6; y += math.sin(a) * 6; path.append((x, y))
        o.line(sc(path), fill=(84, 76, 64, 200), width=int(0.9 * S))
    m = Image.new('L', (W, W), 0); ImageDraw.Draw(m).polygon(sc(pts), fill=255)
    lay.putalpha(ImageChops.multiply(lay.split()[3], m.filter(ImageFilter.GaussianBlur(2 * S))))
    im.alpha_composite(lay)


def mussels(i, seed):
    rng = random.Random(seed)
    im = new()
    mud(im, rng, 64, 64, 46, 36)
    lay = new(); o = ImageDraw.Draw(lay)
    n = (5, 3, 6)[i]
    for k in range(n):
        a = k * 6.283 / n + rng.uniform(-0.4, 0.4); d = rng.uniform(10, 26)
        mussel(o, rng, 64 + math.cos(a) * d, 64 + math.sin(a) * d * 0.8, rng.uniform(10, 14), rng.uniform(0, 6.28), k == 1 or (i == 2 and k == 4))
    drop(lay, im, 80)
    return im


WIL, WILD, WILL = (176, 136, 78), (120, 88, 48), (206, 170, 112)


def trap(o, rng, x0, y0, x1, y1, r0, r1):
    a = math.atan2(y1 - y0, x1 - x0); L = math.hypot(x1 - x0, y1 - y0)
    def P(t, s): 
        r = r0 + (r1 - r0) * t
        return (x0 + math.cos(a) * L * t - math.sin(a) * r * s, y0 + math.sin(a) * L * t + math.cos(a) * r * s)
    body = [P(t / 20, -1) for t in range(21)] + [P(1 - t / 20, 1) for t in range(21)]
    o.polygon(sc(body), fill=WIL + (255,), outline=OL)
    for k in range(1, 28):                                                    # the weave: willow rods along, laced across
        t = k / 28
        o.line(sc([P(t, -1), P(min(1, t + 0.05), 1)]), fill=WILD + (255,), width=int(0.6 * S))
    for s in (-0.5, 0, 0.5):
        o.line(sc([P(t / 10, s) for t in range(11)]), fill=WILL + (255,), width=int(0.7 * S))
    for t in (0.12, 0.4, 0.68, 0.94):                                         # the hoops
        o.line(sc([P(t, -1), P(t, 1)]), fill=WILD + (255,), width=int(1.6 * S))
    mx, my = P(0, 0)                                                         # the funnel mouth at the wide end
    o.ellipse(sc([(mx - r0 * 0.75, my - r0 * 0.75), (mx + r0 * 0.75, my + r0 * 0.75)]), fill=(46, 36, 24, 255), outline=WILD + (255,), width=int(1.2 * S))
    ex, ey = P(1, 0)
    o.ellipse(sc([(ex - 2, ey - 2), (ex + 2, ey + 2)]), fill=WILD + (255,), outline=OL)


def eeltraps(i, seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); o = ImageDraw.Draw(lay)
    if i == 0:
        trap(o, rng, 24, 44, 104, 80, 14, 5)
    elif i == 1:
        trap(o, rng, 20, 86, 92, 36, 12, 4)
        trap(o, rng, 50, 104, 112, 76, 10, 4)
    else:
        trap(o, rng, 100, 30, 30, 92, 13, 5)
        o.line(sc(spline([(103, 28), (112, 40), (104, 54), (114, 70), (108, 88)], 8)), fill=(150, 130, 92, 255), width=int(1.6 * S))   # its rope
    drop(lay, im, 90)
    return im


LEAF, LEAFD, LEAFL = (88, 124, 108), (60, 92, 80), (130, 164, 146)


def rosette(o, rng, cx, cy, r):
    for k in range(9):
        a = k * 0.7 + rng.uniform(-0.2, 0.2); rr = r * rng.uniform(0.8, 1.1)
        tip = (cx + math.cos(a) * rr, cy + math.sin(a) * rr)
        pts = wob((cx + tip[0]) / 2, (cy + tip[1]) / 2, rr * 0.55, rr * 0.32, rng, 16, 0.1, a)
        o.polygon(sc(pts), fill=rng.choice((LEAF, LEAFD)) + (255,), outline=OL)
        o.line(sc([(cx, cy), tip]), fill=LEAFL + (255,), width=int(0.6 * S))


def spray(o, rng, x0, y0, x1, y1):
    o.line(sc([(x0, y0), (x1, y1)]), fill=(110, 140, 80, 255), width=int(1.2 * S))
    for k in range(26):
        t = rng.uniform(0.3, 1.0)
        x, y = x0 + (x1 - x0) * t + rng.uniform(-5, 5), y0 + (y1 - y0) * t + rng.uniform(-5, 5)
        o.ellipse(sc([(x - 1.5, y - 1.5), (x + 1.5, y + 1.5)]), fill=rng.choice(((232, 212, 64), (244, 226, 96), (210, 186, 50))) + (255,))


def leekhead(o, rng, x0, y0, x1, y1):
    o.line(sc([(x0, y0), (x1, y1)]), fill=(140, 150, 110, 255), width=int(1.4 * S))
    o.ellipse(sc([(x1 - 7, y1 - 7), (x1 + 7, y1 + 7)]), fill=(176, 160, 176, 255), outline=OL)
    for k in range(16):
        a, d = rng.uniform(0, 6.28), rng.uniform(0, 5.5)
        x, y = x1 + math.cos(a) * d, y1 + math.sin(a) * d
        o.ellipse(sc([(x - 1, y - 1), (x + 1, y + 1)]), fill=rng.choice(((208, 196, 214), (140, 120, 150))) + (255,))


def gone(i, seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); o = ImageDraw.Draw(lay)
    if i == 0:
        rosette(o, rng, 50, 70, 20); spray(o, rng, 50, 70, 96, 30); spray(o, rng, 50, 70, 30, 30)
    elif i == 1:
        rosette(o, rng, 40, 84, 16); rosette(o, rng, 88, 48, 16)
        spray(o, rng, 88, 48, 108, 16)
        leekhead(o, rng, 30, 40, 70, 22)
    else:
        leekhead(o, rng, 20, 100, 62, 70); leekhead(o, rng, 30, 110, 84, 96); leekhead(o, rng, 100, 104, 92, 56)
        rosette(o, rng, 70, 40, 14); spray(o, rng, 70, 40, 44, 14)
    drop(lay, im, 80)
    return im


for i, L in enumerate('ABC'):
    save(mussels(i, 4690 + i), 'PondMussels', 'PondMussels' + L)
    save(eeltraps(i, 46900 + i), 'EelTraps', 'EelTraps' + L)
    save(gone(i, 469000 + i), 'GoneToSeed', 'GoneToSeed' + L)
