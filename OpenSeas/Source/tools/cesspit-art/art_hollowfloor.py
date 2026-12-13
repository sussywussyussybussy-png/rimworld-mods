# Round 464 of the perfect cesspit: the moonlit hollow's dust (PitPlacesH.cs, the end of HollowLayout).
#   OrangeSoil A/B/C   out on the grey dust: a scuff where a boot or a dragged sledge opened it, and under the grey,
#                      orange: soil of fine orange glass beads, startling, with the grey pushed up in ridges round it
#   BasaltChunks A/B/C on the dark seas: lumps of the sea's basalt, black and full of gas holes, a green glint of
#                      olivine in them
#   Mementos A       a golf ball and the divot it was hit from, and a second ball further off
#   Mementos B       a family photograph in a clear plastic sleeve, face up on the dust, a bootprint by it
#   Mementos C       a hammer and a falcon's feather lying side by side, dropped together
#   128x128 each, drawn at 4x and brought down.
#   python art_hollowfloor.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops
ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (36, 34, 32, 255)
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


DUST, DUSTD, DUSTL = (178, 174, 164, 255), (140, 136, 128, 255), (206, 202, 192, 255)


def bootprint(d, x, y, a, sz=1.0):
    ca, sa = math.cos(a), math.sin(a)
    def P(u, v): return (x + (ca * u - sa * v) * sz, y + (sa * u + ca * v) * sz)
    d.polygon(sc([P(-6, -2.6), P(5, -3), P(7, 0), P(5, 3), P(-6, 2.6), P(-7, 0)]), fill=(150, 146, 138, 200))
    for k in range(5): d.line(sc([P(-5 + k * 2.4, -2.2), P(-5 + k * 2.4, 2.2)]), fill=(120, 116, 108, 220), width=max(1, int(0.8 * S)))


def orange(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    cx, cy, rot = 64 + rng.uniform(-4, 4), 64 + rng.uniform(-4, 4), rng.uniform(-0.8, 0.8)
    L, Wd = rng.uniform(28, 38), rng.uniform(10, 15)
    # the grey pushed up in ridges either side
    d.polygon(sc(wob(cx, cy, L + 6, Wd + 7, rng, 34, 0.1, rot)), fill=DUSTL)
    d.polygon(sc(wob(cx, cy, L + 3, Wd + 3, rng, 34, 0.1, rot)), fill=DUSTD)
    # the orange under it
    soil = wob(cx, cy, L, Wd, rng, 34, 0.14, rot)
    d.polygon(sc(soil), fill=(214, 118, 48, 255))
    for k in range(260):                                                       # the glass beads
        a, r = rng.uniform(0, 6.28), math.sqrt(rng.random())
        x, y = math.cos(a) * L * r * 0.95, math.sin(a) * Wd * r * 0.9
        px, py = cx + x * math.cos(rot) - y * math.sin(rot), cy + x * math.sin(rot) + y * math.cos(rot)
        c = rng.choice([(240, 150, 60, 255), (180, 80, 36, 255), (250, 180, 90, 255), (60, 40, 34, 255)])
        rr = rng.uniform(0.4, 1.0)
        d.ellipse(sc([(px - rr, py - rr), (px + rr, py + rr)]), fill=c)
    # the scuff marks along it
    for k in range(3):
        u = rng.uniform(-L * 0.6, L * 0.6)
        x0, y0 = cx + u * math.cos(rot), cy + u * math.sin(rot)
        d.line(sc([(x0 - math.sin(rot) * Wd * 0.6, y0 + math.cos(rot) * Wd * 0.6), (x0 + math.sin(rot) * Wd * 0.6, y0 - math.cos(rot) * Wd * 0.6)]), fill=(160, 84, 34, 255), width=max(1, int(0.9 * S)))
    for k in range(rng.randint(1, 3)):
        a = rng.uniform(0, 6.28)
        bootprint(d, cx + math.cos(a) * (L + 14), cy + math.sin(a) * (Wd + 14), rng.uniform(0, 6.28))
    im.alpha_composite(lay)
    return im


def basalt(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    rocks = []
    for k in range(rng.randint(5, 8)):
        a, r = rng.uniform(0, 6.28), rng.uniform(0, 32)
        rocks.append((64 + math.cos(a) * r, 64 + math.sin(a) * r * 0.8, rng.uniform(7, 16)))
    rocks.sort(key=lambda t: t[1])
    for x, y, s in rocks:
        body = wob(x, y, s, s * rng.uniform(0.65, 0.85), rng, 9, 0.25, rng.uniform(0, 3))
        d.polygon(sc(body), fill=(62, 62, 68, 255), outline=OL)
        d.polygon(sc(wob(x - s * 0.25, y - s * 0.25, s * 0.5, s * 0.35, rng, 8, 0.2)), fill=(84, 84, 92, 255))
        for j in range(int(s * 1.4)):                                          # the gas holes
            u, v = rng.uniform(-0.7, 0.7) * s, rng.uniform(-0.5, 0.5) * s
            rr = rng.uniform(0.6, 1.6)
            d.ellipse(sc([(x + u - rr, y + v - rr), (x + u + rr, y + v + rr)]), fill=(30, 30, 34, 255))
            d.arc(sc([(x + u - rr, y + v - rr), (x + u + rr, y + v + rr)]), 20, 160, fill=(110, 110, 118, 255), width=max(1, int(0.5 * S)))
        for j in range(rng.randint(1, 3)):                                     # olivine
            u, v = rng.uniform(-0.5, 0.5) * s, rng.uniform(-0.4, 0.4) * s
            d.polygon(sc(wob(x + u, y + v, 1.6, 1.2, rng, 6, 0.3)), fill=(120, 170, 70, 255))
            d.point([((x + u - 0.4) * S, (y + v - 0.4) * S)], fill=(220, 250, 170, 255))
    drop(lay, im, 90)
    return im


def mementos(kind, seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    for k in range(rng.randint(3, 5)):
        bootprint(d, 64 + rng.uniform(-40, 40), 64 + rng.uniform(-36, 36), rng.uniform(0, 6.28))
    obj = new(); o = ImageDraw.Draw(obj)
    if kind == 0:                                                              # the golf balls and the divot
        o.polygon(sc(wob(48, 70, 10, 5, rng, 20, 0.15, 0.3)), fill=DUSTD)
        o.polygon(sc(wob(48, 70, 7, 3, rng, 20, 0.15, 0.3)), fill=(120, 116, 108, 255))
        for (x, y, r) in ((58, 64, 5.5), (94, 46, 5.5)):
            o.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(244, 244, 238, 255), outline=OL)
            for j in range(10):
                a, rr = rng.uniform(0, 6.28), rng.uniform(0, r * 0.75)
                o.ellipse(sc([(x + math.cos(a) * rr - 0.5, y + math.sin(a) * rr - 0.5), (x + math.cos(a) * rr + 0.5, y + math.sin(a) * rr + 0.5)]), fill=(200, 200, 194, 255))
        o.line(sc([(62, 62), (90, 48)]), fill=(196, 192, 182, 140), width=max(1, int(0.8 * S)))
    elif kind == 1:                                                            # the photograph in its sleeve
        cx, cy, rot = 62, 62, 0.25
        def P(u, v): return (cx + u * math.cos(rot) - v * math.sin(rot), cy + u * math.sin(rot) + v * math.cos(rot))
        o.polygon(sc([P(-22, -16), P(22, -16), P(22, 16), P(-22, 16)]), fill=(214, 226, 234, 200), outline=OL)
        o.polygon(sc([P(-19, -13), P(19, -13), P(19, 13), P(-19, 13)]), fill=(250, 248, 240, 255))
        o.polygon(sc([P(-16, -10), P(16, -10), P(16, 10), P(-16, 10)]), fill=(120, 170, 120, 255))
        o.polygon(sc([P(-16, -10), P(16, -10), P(16, -2), P(-16, -2)]), fill=(150, 196, 230, 255))
        for j, (u, h, c) in enumerate(((-10, 12, (170, 60, 60, 255)), (-3, 14, (60, 80, 150, 255)), (4, 9, (220, 180, 60, 255)), (10, 8, (120, 60, 140, 255)))):
            o.polygon(sc([P(u - 2.2, 9), P(u + 2.2, 9), P(u + 2.2, 9 - h * 0.7), P(u - 2.2, 9 - h * 0.7)]), fill=c)
            hx, hy = P(u, 9 - h * 0.7 - 2)
            o.ellipse(sc([(hx - 2, hy - 2), (hx + 2, hy + 2)]), fill=(230, 190, 160, 255))
        o.line(sc([P(-22, -16), P(-8, -16)]), fill=(255, 255, 255, 230), width=max(1, int(1.2 * S)))
    else:                                                                      # the hammer and the feather
        o.line(sc([(40, 80), (78, 52)]), fill=OL, width=int(4.8 * S))
        o.line(sc([(40, 80), (78, 52)]), fill=(150, 110, 70, 255), width=int(3.2 * S))
        o.polygon(sc([(70, 46), (84, 36), (92, 48), (78, 58)]), fill=(120, 124, 132, 255), outline=OL)
        o.polygon(sc([(84, 36), (90, 34), (96, 44), (92, 48)]), fill=(150, 154, 162, 255), outline=OL)
        fx, fy, fa = 56, 96, -0.35
        n = 22
        q = [(fx + math.cos(fa) * t * 2 - math.sin(fa) * math.sin(t / n * 3.14) * 2.5, fy + math.sin(fa) * t * 2 + math.cos(fa) * math.sin(t / n * 3.14) * 2.5) for t in range(n + 1)]
        def wid(i): return 5.5 * math.sin(min(1.0, (i + 2) / (n * 0.35)) * 1.57) * (1 - (i / n) ** 3) if i > 2 else 0.0
        top = [(x - math.sin(fa) * wid(i) * 0.8, y + math.cos(fa) * wid(i) * 0.8) for i, (x, y) in enumerate(q)]
        bot = [(x + math.sin(fa) * wid(i) * 1.2, y - math.cos(fa) * wid(i) * 1.2) for i, (x, y) in enumerate(q)]
        o.polygon(sc(top + bot[::-1]), fill=(170, 140, 104, 255), outline=OL)
        for i in range(4, n - 1, 3):                                           # the bars across the vane
            o.line(sc([q[i], bot[i]]), fill=(96, 72, 52, 255), width=max(1, int(1.2 * S)))
            o.line(sc([q[i + 1], top[i + 1]]), fill=(120, 92, 66, 255), width=max(1, int(0.9 * S)))
        o.line(sc(q), fill=(244, 236, 220, 255), width=max(1, int(1.0 * S)))   # the quill
    drop(obj, lay, 90)
    im.alpha_composite(lay)
    return im


for i, L in enumerate('ABC'):
    save(orange(4640 + i), 'OrangeSoil', 'OrangeSoil' + L)
    save(basalt(46400 + i), 'BasaltChunks', 'BasaltChunks' + L)
    save(mementos(i, 464000 + i), 'Mementos', 'Mementos' + L)
