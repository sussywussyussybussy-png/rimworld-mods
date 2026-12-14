# Round 496 of the perfect cesspit: the salt cathedral's crossing (PitPlacesF.cs, the end of SaltLayout).
#   Kneelers A/B/C    on the inner rose: fat embroidered hassocks, red and blue and gold wool, a cross, a lamb or a
#                     salt crystal worked on top, white with brine at the seams, a knee's dent in some
#   CenserAsh A/B/C   on the outer rose: grey ash in long smears the way the censer swung, red-brown and amber grains
#                     of resin, and sometimes the censer itself on its side on its chains, its lid hanging open
#   128x128 each, drawn at 4x and brought down.
#   python art_saltrose496.py "<staged Textures>/OpenSeas/Cesspit/Features"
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




def darker(c, k): return tuple(max(0, v - k) for v in c[:3]) + (255,)


WOOL = [(168, 40, 44, 255), (44, 70, 140, 255), (40, 110, 70, 255)]
GOLD, CREAM, BRINE = (222, 176, 60, 255), (236, 226, 200, 255), (244, 244, 240, 255)


def hassock(lay, im, rng, cx, cy, a):
    d = ImageDraw.Draw(lay)
    col = rng.choice(WOOL)
    w, h = rng.uniform(13, 16), rng.uniform(10, 12)
    side = rotp([(cx - w, cy - h + 3), (cx + w, cy - h + 3), (cx + w, cy + h + 3), (cx - w, cy + h + 3)], cx, cy, a)
    d.polygon(sc(side), fill=darker(col, 50), outline=OL)                                    # its depth, the side below
    top = rotp([(cx - w, cy - h), (cx + w, cy - h), (cx + w, cy + h), (cx - w, cy + h)], cx, cy, a)
    d.polygon(sc(top), fill=col, outline=OL)
    inner = rotp([(cx - w + 3, cy - h + 3), (cx + w - 3, cy - h + 3), (cx + w - 3, cy + h - 3), (cx - w + 3, cy + h - 3)], cx, cy, a)
    d.line(sc(inner + [inner[0]]), fill=GOLD, width=int(1.0 * S))                            # the border
    for i in range(0, len(inner)):                                                           # the stitched pattern of the border
        p0, p1 = inner[i], inner[(i + 1) % len(inner)]
        for t in range(1, 6):
            x = p0[0] + (p1[0] - p0[0]) * t / 6; y = p0[1] + (p1[1] - p0[1]) * t / 6
            d.ellipse(sc([(x - 0.6, y - 0.6), (x + 0.6, y + 0.6)]), fill=CREAM)
    kind = rng.randint(0, 2)
    if kind == 0:                                                                             # a cross
        for pts in ([(cx - 1.4, cy - 6), (cx + 1.4, cy - 6), (cx + 1.4, cy + 6), (cx - 1.4, cy + 6)], [(cx - 5, cy - 2.4), (cx + 5, cy - 2.4), (cx + 5, cy + 0.4), (cx - 5, cy + 0.4)]):
            d.polygon(sc(rotp(pts, cx, cy, a)), fill=GOLD)
    elif kind == 1:                                                                           # a lamb
        d.ellipse(sc([(cx - 5, cy - 3), (cx + 4, cy + 3)]), fill=CREAM)
        hx, hy = rotp([(cx + 5, cy - 2)], cx, cy, a)[0]
        d.ellipse(sc([(hx - 2, hy - 2), (hx + 2, hy + 2)]), fill=CREAM)
        for k in (-3, 0, 2): lx, ly = rotp([(cx + k, cy + 3)], cx, cy, a)[0]; d.line(sc([(lx, ly), (lx, ly + 2.5)]), fill=CREAM, width=int(0.8 * S))
    else:                                                                                     # a salt crystal
        pts = [(cx, cy - 6), (cx + 5, cy), (cx, cy + 6), (cx - 5, cy)]
        d.polygon(sc(rotp(pts, cx, cy, a)), fill=(240, 236, 250, 255), outline=GOLD)
    # the brine white at the seams
    for i in range(len(top)):
        p0, p1 = top[i], top[(i + 1) % len(top)]
        if rng.random() < 0.6: d.line(sc([p0, p1]), fill=BRINE[:3] + (170,), width=int(1.2 * S))
    if rng.random() < 0.5:                                                                    # a knee's dent
        kx, ky = rotp([(cx + rng.uniform(-4, 4), cy + rng.uniform(-2, 2))], cx, cy, a)[0]
        blurred(lay, lambda dd: dd.ellipse(sc([(kx - 5, ky - 4), (kx + 5, ky + 4)]), fill=(0, 0, 0, 70)), 1.5)


def kneelers(seed):
    rng = random.Random(seed)
    im = new(); lay = new()
    spots = []
    for k in range(rng.randint(2, 3)):
        for t in range(40):
            cx, cy = rng.uniform(30, 98), rng.uniform(30, 98)
            if all((cx - a) ** 2 + (cy - b) ** 2 > 34 ** 2 for a, b in spots): break
        spots.append((cx, cy))
        hassock(lay, im, rng, cx, cy, rng.uniform(-0.4, 0.4))
    drop(lay, im, 90)
    return im


def ash(seed):
    rng = random.Random(seed)
    im = new()
    a = rng.uniform(0, 6.283)
    for k in range(rng.randint(2, 3)):                                                       # the smears, along the swing
        cx, cy = rng.uniform(40, 88), rng.uniform(40, 88)
        L = rng.uniform(24, 40)
        pts = spline([(cx - math.cos(a) * L, cy - math.sin(a) * L), (cx + rng.uniform(-4, 4), cy + rng.uniform(-4, 4)), (cx + math.cos(a) * L, cy + math.sin(a) * L)], 8)
        blurred(im, lambda d: d.polygon(sc(ribbon(pts, rng.uniform(4, 8), rng.uniform(10, 16))), fill=(120, 118, 114, 150)), 2)
    lay = new(); d = ImageDraw.Draw(lay)
    for k in range(rng.randint(30, 50)):                                                     # the grains of resin, unburnt
        x, y = rng.uniform(24, 104), rng.uniform(24, 104); r = rng.uniform(0.6, 1.4)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rng.choice([(150, 70, 40, 255), (210, 150, 50, 255), (120, 50, 30, 255)]))
    im.alpha_composite(lay)
    if rng.random() < 0.7:                                                                   # the censer on its side, on its chains
        lay = new(); d = ImageDraw.Draw(lay)
        cx, cy, b = rng.uniform(52, 76), rng.uniform(52, 76), rng.uniform(0, 6.283)
        bowl = rotp(wob(cx, cy, 10, 8, rng, 24, 0.04, 0), cx, cy, b)
        d.polygon(sc(bowl), fill=(196, 196, 200, 255), outline=OL)
        d.polygon(sc(rotp(wob(cx - 2, cy - 1, 6, 4.5, rng, 20, 0.03, 0), cx, cy, b)), fill=(226, 226, 230, 255))   # the light on it
        for k in range(8):                                                                    # the piercings, a ring of little slits
            t = k / 8 * 6.283
            px, py = rotp([(cx + math.cos(t) * 6.5, cy + math.sin(t) * 5)], cx, cy, b)[0]
            qx, qy = rotp([(cx + math.cos(t) * 8.2, cy + math.sin(t) * 6.4)], cx, cy, b)[0]
            d.line(sc([(px, py), (qx, qy)]), fill=OL, width=int(0.9 * S))
        d.ellipse(sc([(cx - 1.6, cy - 1.6), (cx + 1.6, cy + 1.6)]), fill=(150, 150, 156, 255), outline=OL)
        lx, ly = rotp([(cx + 12, cy - 4)], cx, cy, b)[0]                                     # the lid, hanging open
        d.polygon(sc(rotp(wob(cx + 15, cy - 5, 6, 4, rng, 18, 0.04, 0.5), cx, cy, b)), fill=(176, 176, 182, 255), outline=OL)
        for k in range(3):                                                                    # the chains
            sx, sy = rotp([(cx - 9, cy - 4 + k * 4)], cx, cy, b)[0]
            pts = spline([(sx, sy), (sx - 10 + rng.uniform(-3, 3), sy + rng.uniform(-6, 6)), (sx - 22 + rng.uniform(-4, 4), sy + rng.uniform(-10, 10))], 8)
            for i in range(0, len(pts), 2):
                x, y = pts[i]; d.ellipse(sc([(x - 0.9, y - 0.7), (x + 0.9, y + 0.7)]), outline=(150, 150, 156, 255), width=int(0.5 * S))
        drop(lay, im, 80)
    return im


for i, n in enumerate('ABC'):
    save(kneelers(4960 + i), 'Kneelers', 'Kneelers' + n)
    save(ash(4970 + i), 'CenserAsh', 'CenserAsh' + n)
print('ok')
