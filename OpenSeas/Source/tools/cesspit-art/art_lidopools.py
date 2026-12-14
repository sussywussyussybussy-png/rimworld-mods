# Round 477 of the perfect cesspit: the drowned lido's pools and front (PitPlaces28.cs, the end of LidoLayout).
#   LostInPool A/B/C     on the pale blue tiles of the pools' floors, now full of air: what was lost in the water, a
#                        flat rubber ring, goggles, one sandal, hair grips, pennies, a stopped wristwatch
#   DroppedTowels A/B/C  on the white terrace round the pools: towels dropped and dried stiff as they fell, a striped
#                        one spread out, a white one in a heap, a child's with a duck on it
#   WrackLine A/B/C      on the front past the lido wall: wrack blown up off the beach, black weed in a tangle along a
#                        line, razor shells, a crab's back, a bit of rope, a cuttlebone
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




def ring(o, rng, cx, cy, r, col):
    o.ellipse(sc([(cx - r, cy - r * 0.8), (cx + r, cy + r * 0.8)]), fill=col + (255,), outline=OL)
    o.ellipse(sc([(cx - r * 0.45, cy - r * 0.36), (cx + r * 0.45, cy + r * 0.36)]), fill=(0, 0, 0, 0), outline=OL)
    for k in range(4):                                                        # stripes on it
        a = k * 1.57 + 0.3
        o.line(sc([(cx + math.cos(a) * r * 0.5, cy + math.sin(a) * r * 0.4), (cx + math.cos(a) * r * 0.98, cy + math.sin(a) * r * 0.78)]), fill=(250, 250, 246, 255), width=int(2.2 * S))
    o.arc(sc([(cx - r * 0.85, cy - r * 0.7), (cx + r * 0.2, cy)]), 190, 260, fill=(255, 255, 255, 200), width=int(1.0 * S))


def goggles(o, cx, cy, a):
    for s in (-1, 1):
        x, y = cx + math.cos(a) * 5 * s, cy + math.sin(a) * 5 * s
        o.ellipse(sc([(x - 4, y - 3), (x + 4, y + 3)]), fill=(60, 120, 140, 220), outline=OL)
        o.ellipse(sc([(x - 2.5, y - 2), (x - 0.5, y - 0.5)]), fill=(230, 250, 255, 255))
    o.line(sc([(cx - math.cos(a) * 9, cy - math.sin(a) * 9), (cx - math.cos(a) * 16, cy - math.sin(a) * 16 + 6)]), fill=(30, 30, 30, 255), width=int(0.9 * S))
    o.line(sc([(cx + math.cos(a) * 9, cy + math.sin(a) * 9), (cx + math.cos(a) * 16, cy + math.sin(a) * 16 + 6)]), fill=(30, 30, 30, 255), width=int(0.9 * S))


def sandal(o, cx, cy, a):
    pts = rotp([(cx - 12, cy - 3), (cx + 10, cy - 4.5), (cx + 13, cy), (cx + 10, cy + 4.5), (cx - 12, cy + 3), (cx - 14, cy)], cx, cy, a)
    o.polygon(sc(pts), fill=(196, 150, 100, 255), outline=OL)
    for t in (-4, 4):
        q = rotp([(cx + t, cy - 4.5), (cx + t + 2, cy + 4.5)], cx, cy, a)
        o.line(sc(q), fill=(120, 70, 40, 255), width=int(1.6 * S))


def coin(o, rng, x, y):
    r = rng.uniform(2.2, 3)
    o.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rng.choice(((170, 110, 60), (150, 150, 140), (130, 150, 110))) + (255,), outline=OL)


def watch(o, cx, cy, a):
    q = rotp([(cx - 14, cy), (cx + 14, cy)], cx, cy, a)
    o.line(sc(q), fill=(140, 100, 60, 255), width=int(3 * S))
    o.ellipse(sc([(cx - 5, cy - 5), (cx + 5, cy + 5)]), fill=(236, 230, 210, 255), outline=(180, 160, 90, 255))
    o.line(sc([(cx, cy), (cx + 0.5, cy - 3.5)]), fill=OL, width=int(0.6 * S))
    o.line(sc([(cx, cy), (cx + 2.5, cy + 1)]), fill=OL, width=int(0.6 * S))


def lost(i, seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); o = ImageDraw.Draw(lay)
    if i == 0:
        ring(o, rng, 58, 60, 22, (230, 80, 70)); goggles(o, 96, 96, 0.4)
    elif i == 1:
        sandal(o, 50, 48, 0.6); watch(o, 86, 84, -0.3)
    else:
        ring(o, rng, 74, 52, 16, (250, 200, 60)); sandal(o, 42, 92, 2.2); goggles(o, 94, 100, -0.8)
    for k in range((7, 5, 4)[i]):
        coin(o, rng, 64 + rng.uniform(-48, 48), 64 + rng.uniform(-48, 48))
    for k in range(3):                                                        # hair grips
        x, y = 64 + rng.uniform(-44, 44), 64 + rng.uniform(-44, 44); a = rng.uniform(0, 3.14)
        o.line(sc([(x, y), (x + math.cos(a) * 7, y + math.sin(a) * 7)]), fill=(40, 36, 34, 255), width=int(0.8 * S))
        o.line(sc([(x, y), (x + math.cos(a + 0.12) * 7, y + math.sin(a + 0.12) * 7)]), fill=(40, 36, 34, 255), width=int(0.8 * S))
    drop(lay, im, 70)
    return im


def towel(o, rng, cx, cy, w, h, a, base, stripe, duck=False, heap=False):
    if heap:
        for k in range(5):
            pts = wob(cx + rng.uniform(-6, 6), cy + rng.uniform(-5, 5), w * rng.uniform(0.35, 0.5), h * rng.uniform(0.35, 0.5), rng, 18, 0.18, rng.uniform(0, 3))
            o.polygon(sc(pts), fill=tuple(max(0, v - k * 8) for v in base) + (255,), outline=OL)
        return
    pts = rotp([(cx - w, cy - h), (cx + w, cy - h + 2), (cx + w - 2, cy + h), (cx - w + 3, cy + h - 1)], cx, cy, a)
    o.polygon(sc(pts), fill=base + (255,), outline=OL)
    if stripe:
        for k in range(-2, 3):
            q = rotp([(cx - w + 1, cy + k * h * 0.36), (cx + w - 1, cy + k * h * 0.36 + 1)], cx, cy, a)
            o.line(sc(q), fill=stripe + (255,), width=int(2.6 * S))
    for e in (-1, 1):                                                         # the fringe at the ends
        for k in range(8):
            t = -h + k * (2 * h / 7.0)
            q = rotp([(cx + e * w, cy + t), (cx + e * (w + 3), cy + t)], cx, cy, a)
            o.line(sc(q), fill=base + (255,), width=int(0.8 * S))
    pts2 = rotp([(cx + w * 0.3, cy - h), (cx + w, cy - h + 2), (cx + w * 0.55, cy - h * 0.2)], cx, cy, a)
    o.polygon(sc(pts2), fill=tuple(max(0, v - 30) for v in base) + (255,), outline=OL)    # a corner turned over
    if duck:
        q = rotp([(cx - w * 0.3, cy + h * 0.2)], cx, cy, a)[0]
        o.ellipse(sc([(q[0] - 5, q[1] - 3.5), (q[0] + 5, q[1] + 3.5)]), fill=(250, 220, 60, 255), outline=OL)
        o.ellipse(sc([(q[0] + 2, q[1] - 6), (q[0] + 7, q[1] - 1)]), fill=(250, 220, 60, 255), outline=OL)
        o.polygon(sc([(q[0] + 7, q[1] - 4), (q[0] + 10, q[1] - 3), (q[0] + 7, q[1] - 2)]), fill=(240, 130, 40, 255))


def towels(i, seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); o = ImageDraw.Draw(lay)
    if i == 0: towel(o, rng, 64, 64, 34, 18, 0.3, (240, 236, 226), (60, 110, 190))
    elif i == 1: towel(o, rng, 60, 66, 46, 38, 0, (238, 196, 186), None, heap=True)
    else: towel(o, rng, 62, 62, 24, 16, -0.5, (130, 200, 230), None, duck=True)
    drop(lay, im, 80)
    return im


def wrack(i, seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); o = ImageDraw.Draw(lay)
    y0 = 64 + rng.uniform(-8, 8); tilt = rng.uniform(-0.3, 0.3)
    for k in range(60):                                                       # the weed, along the line
        x = rng.uniform(8, 120); y = y0 + (x - 64) * tilt + rng.gauss(0, 6)
        a = rng.uniform(-0.6, 0.6) + tilt
        L = rng.uniform(6, 16)
        col = rng.choice(((50, 46, 30), (70, 62, 34), (40, 44, 30), (96, 80, 40)))
        o.line(sc(spline([(x, y), (x + math.cos(a) * L * 0.5, y + math.sin(a) * L * 0.5 + rng.uniform(-2, 2)), (x + math.cos(a) * L, y + math.sin(a) * L)], 6)), fill=col + (255,), width=int(rng.uniform(1.4, 2.6) * S))
        if rng.random() < 0.3:                                                # bladders
            o.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=(90, 80, 40, 255), outline=OL)
    for k in range(rng.randint(2, 3)):                                        # razor shells
        x = rng.uniform(20, 108); y = y0 + (x - 64) * tilt + rng.uniform(-12, 12); a = rng.uniform(0, 3.14)
        q = rotp([(x - 8, y - 1.4), (x + 8, y - 1.4), (x + 8, y + 1.4), (x - 8, y + 1.4)], x, y, a)
        o.polygon(sc(q), fill=(220, 206, 180, 255), outline=OL)
    if i != 1:                                                                # a crab's back
        x = rng.uniform(30, 98); y = y0 + rng.uniform(-14, 14)
        o.polygon(sc(wob(x, y, 7, 5, rng, 18, 0.06)), fill=(210, 110, 70, 255), outline=OL)
        o.arc(sc([(x - 5, y - 3), (x + 5, y + 3)]), 200, 340, fill=(240, 170, 130, 255), width=int(0.8 * S))
    if i != 0:                                                                # a bit of rope, a cuttlebone
        x = rng.uniform(30, 98); y = y0 + rng.uniform(-16, 16)
        o.line(sc(spline([(x - 14, y), (x - 4, y - 5), (x + 6, y + 3), (x + 16, y - 2)], 8)), fill=(196, 160, 100, 255), width=int(2.2 * S))
        x2 = rng.uniform(30, 98); y2 = y0 + rng.uniform(-16, 16)
        o.polygon(sc(wob(x2, y2, 9, 3.6, rng, 18, 0.03, rng.uniform(0, 3))), fill=(246, 244, 236, 255), outline=OL)
    drop(lay, im, 70)
    return im


for i, L in enumerate('ABC'):
    save(lost(i, 4770 + i), 'LostInPool', 'LostInPool' + L)
    save(towels(i, 47700 + i), 'DroppedTowels', 'DroppedTowels' + L)
    save(wrack(i, 477000 + i), 'WrackLine', 'WrackLine' + L)
