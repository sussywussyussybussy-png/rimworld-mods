# Round 468 of the perfect cesspit: the drowned garage town's square, its garage and its outskirts (PitPlacesC.cs, the
# end of GarageLayout).
#   Newspapers A/B/C  on the square's cobbles: the newsagent's papers blown out across the square, sheets of grey print
#                     with a black headline and a photograph, some folded, one balled up
#   OilStains A/B/C   on the garage's concrete, its forecourt, workshop, back lane and yard: oil dropped from the sumps
#                     of cars that stood there, black at the middle, rainbowed round the edge, a drip trail
#   Hubcaps A/B/C     out past the shops, on the open ground: hubcaps come off the cars and rolled away, chrome rings
#                     and a boss in the middle, one dented, one lying face down with the dark inside showing
#   128x128 each, drawn at 4x and brought down.
#   python art_garagefloor.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def sheet(o, rng, cx, cy, w, h, a, fold):
    def R(pts): return rotp(pts, cx, cy, a)
    paper = rng.choice(((226, 222, 210), (214, 210, 196), (232, 228, 216)))
    o.polygon(sc(R([(cx - w / 2, cy - h / 2), (cx + w / 2, cy - h / 2), (cx + w / 2, cy + h / 2), (cx - w / 2, cy + h / 2)])), fill=paper + (255,), outline=OL)
    if fold:
        o.line(sc(R([(cx, cy - h / 2), (cx, cy + h / 2)])), fill=(170, 166, 154, 255), width=max(1, int(1.0 * S)))
    o.polygon(sc(R([(cx - w * 0.44, cy - h * 0.44), (cx + w * 0.44, cy - h * 0.44), (cx + w * 0.44, cy - h * 0.32), (cx - w * 0.44, cy - h * 0.32)])), fill=(30, 28, 26, 255))
    ph = [(cx - w * 0.42, cy - h * 0.26), (cx - w * 0.02, cy - h * 0.26), (cx - w * 0.02, cy + h * 0.02), (cx - w * 0.42, cy + h * 0.02)]
    o.polygon(sc(R(ph)), fill=(120, 116, 108, 255))
    o.polygon(sc(R([(cx - w * 0.36, cy - h * 0.04), (cx - w * 0.26, cy - h * 0.18), (cx - w * 0.14, cy - h * 0.1), (cx - w * 0.06, cy - h * 0.04)])), fill=(80, 76, 70, 255))
    for col in range(3):
        x0 = cx - w * 0.42 + col * w * 0.29
        y0 = cy + h * 0.08 if col == 0 else cy - h * 0.26
        y = y0
        while y < cy + h * 0.42:
            if col == 0 or True:
                o.line(sc(R([(x0, y), (x0 + w * 0.25, y)])), fill=(140, 136, 128, 255), width=max(1, int(0.8 * S)))
            y += 3.2
    return paper


def newspapers(i, seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); o = ImageDraw.Draw(lay)
    for k in range((2, 3, 2)[i]):
        sheet(o, rng, rng.uniform(40, 88), rng.uniform(40, 88), rng.uniform(30, 38), rng.uniform(38, 46), rng.uniform(-0.9, 0.9), rng.random() < 0.5)
    if i != 1:                                                               # a sheet balled up
        bx, by = rng.uniform(30, 98), rng.uniform(30, 98)
        o.polygon(sc(wob(bx, by, 7, 6, rng, n=14, w=0.25)), fill=(220, 216, 202, 255), outline=OL)
        for k in range(5):
            a = rng.uniform(0, 6.28)
            o.line(sc([(bx, by), (bx + math.cos(a) * 5, by + math.sin(a) * 5)]), fill=(150, 146, 136, 255), width=max(1, int(0.8 * S)))
    drop(lay, im, 70)
    return im


def oil(seed):
    rng = random.Random(seed)
    im = new()
    cx, cy = 62 + rng.uniform(-8, 8), 62 + rng.uniform(-8, 8)
    rx, ry = rng.uniform(26, 34), rng.uniform(18, 24)
    rot = rng.uniform(0, 3.14)
    out = wob(cx, cy, rx, ry, rng, n=36, w=0.18, rot=rot)
    sheen = new(); sd = ImageDraw.Draw(sheen)
    cols = [(200, 60, 160), (60, 180, 120), (230, 200, 60), (70, 120, 230)]
    for k, c in enumerate(cols):                                             # the rainbow round its edge
        f = 1.0 - k * 0.07
        sd.polygon(sc(wob(cx, cy, rx * f, ry * f, random.Random(seed + k), n=36, w=0.16, rot=rot)), fill=c + (110,))
    im.alpha_composite(sheen.filter(ImageFilter.GaussianBlur(1.6 * S)))
    lay = new(); ImageDraw.Draw(lay).polygon(sc(wob(cx, cy, rx * 0.72, ry * 0.72, rng, n=32, w=0.14, rot=rot)), fill=(22, 18, 16, 225))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(2.2 * S)))
    lay = new(); d = ImageDraw.Draw(lay)
    d.polygon(sc(wob(cx - 2, cy - 1, rx * 0.5, ry * 0.5, rng, n=24, w=0.12, rot=rot)), fill=(12, 10, 10, 220))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(1.2 * S)))
    hi = new(); ImageDraw.Draw(hi).polygon(sc(wob(cx - rx * 0.25, cy - ry * 0.3, rx * 0.22, ry * 0.08, rng, n=16, w=0.1, rot=rot)), fill=(180, 190, 210, 90))
    im.alpha_composite(hi.filter(ImageFilter.GaussianBlur(1.0 * S)))
    trail = new(); td = ImageDraw.Draw(trail)                                # a drip trail
    a = rng.uniform(0, 6.28)
    dist = 0.0
    for k in range(4):
        dist += rng.uniform(5, 11)
        b = a + rng.uniform(-0.15, 0.15)
        x, y = cx + math.cos(b) * (rx * 0.8 + dist), cy + math.sin(b) * (ry * 0.8 + dist)
        r = rng.uniform(1.4, 3.0) * (1 - k * 0.15)
        td.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(20, 16, 14, 200))
    im.alpha_composite(trail.filter(ImageFilter.GaussianBlur(0.7 * S)))
    return im


CH, CHD, CHL = (196, 200, 206), (120, 124, 132), (246, 248, 252)


def hubcap(o, im, rng, cx, cy, r, face_down, dent):
    if face_down:
        o.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), fill=CHD + (255,), outline=OL)
        o.ellipse(sc([(cx - r * 0.86, cy - r * 0.86), (cx + r * 0.86, cy + r * 0.86)]), fill=(44, 42, 44, 255))
        o.ellipse(sc([(cx - r * 0.3, cy - r * 0.3), (cx + r * 0.3, cy + r * 0.3)]), fill=(70, 66, 64, 255))
        for k in range(4):
            a = k * 1.57 + 0.4
            o.line(sc([(cx + math.cos(a) * r * 0.34, cy + math.sin(a) * r * 0.34), (cx + math.cos(a) * r * 0.8, cy + math.sin(a) * r * 0.8)]), fill=(96, 92, 90, 255), width=int(1.4 * S))
        return
    o.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), fill=CH + (255,), outline=OL)
    for f, c in ((0.88, CHD), (0.8, CH), (0.56, CHD), (0.5, CHL), (0.22, CHD), (0.16, CHL)):
        o.ellipse(sc([(cx - r * f, cy - r * f), (cx + r * f, cy + r * f)]), fill=c + (255,))
    for k in range(8):                                                       # the slots
        a = k * 0.785 + 0.2
        x, y = cx + math.cos(a) * r * 0.68, cy + math.sin(a) * r * 0.68
        o.ellipse(sc([(x - r * 0.07, y - r * 0.07), (x + r * 0.07, y + r * 0.07)]), fill=(40, 38, 40, 255))
    o.chord(sc([(cx - r * 0.8, cy - r * 0.8), (cx + r * 0.8, cy + r * 0.8)]), 200, 250, fill=(255, 255, 255, 200))
    if dent:
        a = rng.uniform(0, 6.28)
        x, y = cx + math.cos(a) * r * 0.75, cy + math.sin(a) * r * 0.75
        o.polygon(sc([(x - 4, y - 2), (x + 3, y - 3), (x + 4, y + 3), (x - 2, y + 4)]), fill=CHD + (255,))
    for k in range(rng.randint(2, 5)):                                       # rust
        a, d = rng.uniform(0, 6.28), rng.uniform(0.3, 0.9)
        x, y = cx + math.cos(a) * r * d, cy + math.sin(a) * r * d
        s = rng.uniform(1.2, 2.4)
        o.ellipse(sc([(x - s, y - s), (x + s, y + s)]), fill=(150, 86, 46, 230))


def hubcaps(i, seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); o = ImageDraw.Draw(lay)
    if i == 0: hubcap(o, im, rng, 62, 64, 24, False, True)
    elif i == 1:
        hubcap(o, im, rng, 48, 54, 20, True, False)
        hubcap(o, im, rng, 84, 82, 18, False, False)
    else:
        hubcap(o, im, rng, 64, 62, 22, False, False)
        o.ellipse(sc([(28, 92), (40, 104)]), fill=(150, 154, 160, 255), outline=OL)     # a wheel nut gone with it
        o.ellipse(sc([(31, 95), (37, 101)]), fill=(70, 70, 74, 255))
    drop(lay, im, 90)
    return im


for i, L in enumerate('ABC'):
    save(newspapers(i, 4680 + i), 'Newspapers', 'Newspapers' + L)
    save(oil(46800 + i), 'OilStains', 'OilStains' + L)
    save(hubcaps(i, 468000 + i), 'Hubcaps', 'Hubcaps' + L)
