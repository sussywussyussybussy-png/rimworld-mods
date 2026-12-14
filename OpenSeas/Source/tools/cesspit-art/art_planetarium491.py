# Round 491 of the perfect cesspit: the drowned planetarium (PitPlacesA.cs, PlanetariumLayout).
#   ZodiacPavers A/B/C        the corners round the dome: one or two big square slabs of pale stone, each inlaid in
#                             green-gone brass with a sign of the sky that never was (a ring of stars, a crooked crown,
#                             a three-tailed fish), the joints dark, sometimes a name chalked beside
#   MeteoriteFragments A/B/C  beside the planet walk: black pitted stones with a fusion crust, rust bleeding at the edges,
#                             one cut and polished to show the criss-cross lines, a little card beside it
#   128x128 each, drawn at 4x and brought down.
#   python art_planetarium491.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


BR, BRL = (110, 150, 120, 255), (170, 200, 160, 255)


def sign(d, kind, x, y, s):
    w = int(1.6 * S)
    if kind == 0:                                                                                # a ring of stars
        for k in range(7):
            a = k * 6.283 / 7
            sx, sy = x + math.cos(a) * s, y + math.sin(a) * s
            d.polygon(sc([(sx, sy - 3.6), (sx + 1.1, sy - 1.1), (sx + 3.6, sy), (sx + 1.1, sy + 1.1), (sx, sy + 3.6), (sx - 1.1, sy + 1.1), (sx - 3.6, sy), (sx - 1.1, sy - 1.1)]), fill=BR)
        d.ellipse(sc([(x - s * 0.5, y - s * 0.5), (x + s * 0.5, y + s * 0.5)]), outline=BR, width=w)
    elif kind == 1:                                                                              # a crooked crown
        pts = [(x - s, y + s * 0.6), (x - s, y - s * 0.3), (x - s * 0.5, y + s * 0.1), (x - s * 0.1, y - s * 0.8), (x + s * 0.3, y), (x + s * 0.9, y - s * 0.6), (x + s, y + s * 0.6)]
        d.line(sc(pts + [pts[0]]), fill=BR, width=w)
        for px, py in pts[1:-1:2]: d.ellipse(sc([(px - 1.4, py - 1.4), (px + 1.4, py + 1.4)]), fill=BRL)
    else:                                                                                        # a fish with three tails
        d.ellipse(sc([(x - s * 0.6, y - s * 0.35), (x + s * 0.7, y + s * 0.35)]), outline=BR, width=w)
        for t in (-1, 0, 1):
            d.line(sc([(x - s * 0.6, y), (x - s * 1.1, y + t * s * 0.6)]), fill=BR, width=w)
        d.ellipse(sc([(x + s * 0.35 - 1.2, y - 1.2), (x + s * 0.35 + 1.2, y + 1.2)]), fill=BRL)


def slab(o, im, rng, cx, cy, size, a, kind):
    lay = new(); d = ImageDraw.Draw(lay)
    base = rng.choice([(206, 200, 186), (196, 192, 182), (214, 206, 188)])
    h = size / 2
    pts = rotp([(cx - h, cy - h), (cx + h, cy - h), (cx + h, cy + h), (cx - h, cy + h)], cx, cy, a)
    d.polygon(sc(pts), fill=base + (255,), outline=(90, 86, 80, 255))
    for k in range(10):                                                                          # a few speckles and a crack
        x, y = cx + rng.uniform(-h + 2, h - 2), cy + rng.uniform(-h + 2, h - 2)
        d.ellipse(sc([(x - 0.6, y - 0.6), (x + 0.6, y + 0.6)]), fill=darker(base, 40))
    if rng.random() < 0.5:
        x0, y0 = cx + rng.uniform(-h, h) * 0.8, cy - h + 1
        d.line(sc([(x0, y0), (x0 + rng.uniform(-4, 4), y0 + h * 0.6), (x0 + rng.uniform(-6, 6), y0 + h * 1.1)]), fill=darker(base, 60), width=max(1, int(0.6 * S)))
    rr = h * 0.82
    ring = rotp([(cx, cy)], cx, cy, a)[0]
    d.ellipse(sc([(cx - rr, cy - rr), (cx + rr, cy + rr)]), outline=BR, width=int(1.2 * S))
    sign(d, kind, cx, cy, h * 0.5)
    drop(lay, im, 40)


def pavers(seed):
    rng = random.Random(seed)
    im = new()
    n = rng.choice([1, 2, 2])
    kinds = list(range(3)); rng.shuffle(kinds)
    if n == 1: slab(None, im, rng, 64, 64, 56, rng.uniform(-0.15, 0.15), kinds[0])
    else:
        slab(None, im, rng, 44, 50, 42, rng.uniform(-0.12, 0.12), kinds[0])
        slab(None, im, rng, 84, 80, 42, rng.uniform(-0.12, 0.12), kinds[1])
    if rng.random() < 0.4:                                                                       # a name in chalk
        lay = new(); d = ImageDraw.Draw(lay)
        x, y = rng.uniform(30, 70), rng.choice([18, 108])
        for k in range(5):
            d.line(sc([(x + k * 5, y + rng.uniform(-2, 2)), (x + k * 5 + 3, y + rng.uniform(-3, 3))]), fill=(246, 246, 240, 200), width=max(1, int(0.8 * S)))
        im.alpha_composite(lay)
    return im


def rock(o, im, rng, cx, cy, r, cut):
    lay = new(); d = ImageDraw.Draw(lay)
    pts = wob(cx, cy, r, r * rng.uniform(0.7, 0.9), rng, 22, 0.18, rng.uniform(0, 3))
    d.polygon(sc(pts), fill=(46, 42, 40, 255), outline=OL)
    m = Image.new('L', (W, W), 0); ImageDraw.Draw(m).polygon(sc(pts), fill=255)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(int(r * 2.2)):                                                                # the thumbprints
        a = rng.uniform(0, 6.283); dd = r * math.sqrt(rng.random()) * 0.9; rr = rng.uniform(r * 0.12, r * 0.25)
        x, y = cx + math.cos(a) * dd, cy + math.sin(a) * dd
        gd.ellipse(sc([(x - rr, y - rr), (x + rr, y + rr)]), fill=(26, 24, 22, 200))
        gd.arc(sc([(x - rr, y - rr), (x + rr, y + rr)]), 200, 320, fill=(110, 104, 98, 200), width=max(1, int(0.6 * S)))
    for k in range(int(r * 0.6)):                                                                # rust at the edges
        a = rng.uniform(0, 6.283)
        x, y = cx + math.cos(a) * r * 0.85, cy + math.sin(a) * r * 0.7
        rr = rng.uniform(1, 2.4)
        gd.ellipse(sc([(x - rr, y - rr), (x + rr, y + rr)]), fill=(160, 80, 40, 170))
    if cut:                                                                                      # the cut face, the criss-cross lines
        fx = [(cx - r * 0.5, cy - r * 0.4), (cx + r * 0.5, cy - r * 0.5), (cx + r * 0.55, cy + r * 0.35), (cx - r * 0.45, cy + r * 0.45)]
        gd.polygon(sc(fx), fill=(170, 174, 180, 255))
        for k in range(-3, 4):
            gd.line(sc([(cx - r * 0.5 + k * 2.5, cy - r * 0.45), (cx - r * 0.2 + k * 2.5, cy + r * 0.45)]), fill=(120, 124, 132, 255), width=max(1, int(0.6 * S)))
            gd.line(sc([(cx - r * 0.5, cy + k * 2.2), (cx + r * 0.5, cy + k * 2.2 - 1.5)]), fill=(140, 144, 152, 255), width=max(1, int(0.5 * S)))
    lm = new(); lm.paste(g, (0, 0), ImageChops.multiply(m, g.split()[3]))
    lay.alpha_composite(lm)
    drop(lay, im, 70)


def meteors(seed):
    rng = random.Random(seed)
    im = new()
    n = rng.randint(2, 4)
    cut = seed % 3 != 0
    for k in range(n):
        rock(None, im, rng, rng.uniform(30, 98), rng.uniform(30, 98), rng.uniform(13, 18) if k == 0 else rng.uniform(6, 10), cut and k == 0)
    if cut:                                                                                      # the card
        lay = new(); d = ImageDraw.Draw(lay)
        x, y = rng.uniform(30, 90), rng.uniform(96, 108)
        d.rectangle(sc([(x - 8, y - 4), (x + 8, y + 4)]), fill=(238, 232, 214, 255), outline=OL)
        for j in range(2): d.line(sc([(x - 6, y - 1.5 + j * 3), (x + 5, y - 1.5 + j * 3)]), fill=(120, 110, 100, 255), width=max(1, int(0.5 * S)))
        drop(lay, im, 50)
    return im


for n, sd in zip('ABC', (4911, 4912, 4913)):
    save(pavers(sd), 'ZodiacPavers', 'ZodiacPavers' + n)
    save(meteors(sd + 10), 'MeteoriteFragments', 'MeteoriteFragments' + n)
print('ok')
