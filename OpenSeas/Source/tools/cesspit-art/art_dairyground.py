# Round 450 of the perfect cesspit: the drowned dairy's yard and pastures (PitPlaces10.cs, the end of DairyLayout).
#   StrawWisps A/B/C   in the farmyard: straw pulled off the hay cart and the barn's bales and trodden about the
#                      cobbles, wisps and drifts of it, pale gold, a few stalks with the ear still on
#   CowPats A/B/C      out on the grass: cow pats, dried and crusted, the grass coming up rank round them
#   Buttercups A/B/C   out on the grass: a patch of buttercups and white clover among the tufts, the yellow cups open
#   128x128 each, drawn at 4x and brought down.
#   python art_dairyground.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def soft_shadow(im, lay, a=60, dx=1, dy=2):
    alpha = lay.split()[3].filter(ImageFilter.GaussianBlur(1.4 * S))
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(alpha.point(lambda v: v * a // 255))
    im.alpha_composite(ImageChops.offset(sh, int(dx * S), int(dy * S)))


def straw(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    cols = [(226, 196, 110, 255), (206, 172, 90, 255), (240, 216, 140, 255), (180, 146, 74, 255)]
    for blob_ in range(rng.randint(2, 3)):                                     # drifts, then loose wisps
        cx, cy = 64 + rng.gauss(0, 18), 64 + rng.gauss(0, 16)
        a0 = rng.uniform(0, 3.14)
        for k in range(rng.randint(50, 80)):
            a = a0 + rng.gauss(0, 0.5); L = rng.uniform(8, 18)
            x, y = cx + rng.gauss(0, 9), cy + rng.gauss(0, 6)
            mid = (x + math.cos(a) * L / 2 + rng.uniform(-1.5, 1.5), y + math.sin(a) * L / 2 + rng.uniform(-1.5, 1.5))
            d.line(sc(spline([(x, y), mid, (x + math.cos(a) * L, y + math.sin(a) * L)], 4)), fill=rng.choice(cols), width=max(1, int(rng.uniform(0.6, 1.1) * S)))
    for k in range(rng.randint(14, 22)):
        a = rng.uniform(0, 6.28); L = rng.uniform(8, 16)
        x, y = 64 + rng.uniform(-48, 48), 64 + rng.uniform(-48, 48)
        d.line(sc([(x, y), (x + math.cos(a) * L, y + math.sin(a) * L)]), fill=rng.choice(cols), width=max(1, int(0.8 * S)))
        if rng.random() < 0.3:                                                 # an ear still on the stalk
            ex, ey = x + math.cos(a) * L, y + math.sin(a) * L
            for j in range(4):
                t = j * 1.4
                d.ellipse(sc([(ex + math.cos(a) * t - 0.9, ey + math.sin(a) * t - 0.9), (ex + math.cos(a) * t + 0.9, ey + math.sin(a) * t + 0.9)]), fill=(196, 160, 80, 255))
    soft_shadow(im, lay, 70)
    im.alpha_composite(lay)
    return im


def pats(seed):
    rng = random.Random(seed)
    im = new()
    spots = [(44, 50), (84, 60), (58, 86), (90, 92)]
    rng.shuffle(spots)
    for k in range(rng.randint(1, 3)):
        cx, cy = spots[k][0] + rng.uniform(-6, 6), spots[k][1] + rng.uniform(-6, 6)
        r = rng.uniform(10, 15)
        # rank grass round it first
        d = ImageDraw.Draw(im)
        for j in range(40):
            a = rng.uniform(0, 6.28); rr = r * rng.uniform(1.0, 1.7)
            x, y = cx + math.cos(a) * rr, cy + math.sin(a) * rr
            b = a + rng.uniform(-0.6, 0.6); L = rng.uniform(4, 8)
            d.line(sc([(x, y), (x + math.cos(b) * L, y + math.sin(b) * L)]), fill=rng.choice([(70, 120, 50, 255), (96, 140, 60, 255), (60, 100, 44, 255)]), width=max(1, int(0.9 * S)))
        shadow(im, cx + 1, cy + 2, r * 1.05, r * 0.85, 70)
        # the pat: concentric slumped rings, a dry crust, cracks
        lay = new(); ld = ImageDraw.Draw(lay)
        for ring, (k2, col) in enumerate([(1.0, (92, 70, 44, 255)), (0.76, (108, 84, 52, 255)), (0.52, (96, 74, 46, 255)), (0.28, (118, 92, 58, 255))]):
            pts = []
            for i in range(36):
                a = i / 36.0 * 6.283
                q = r * k2 * rng.uniform(0.9, 1.08)
                pts.append((cx + math.cos(a) * q + ring * 0.8, cy + math.sin(a) * q * 0.85 - ring * 0.6))
            ld.polygon(sc(pts), fill=col, outline=(60, 44, 28, 255) if ring == 0 else None)
        for j in range(6):
            a = rng.uniform(0, 6.28); x, y = cx + math.cos(a) * r * 0.3, cy + math.sin(a) * r * 0.25
            ld.line(sc([(x, y), (x + math.cos(a) * r * 0.5, y + math.sin(a) * r * 0.42)]), fill=(70, 52, 32, 255), width=max(1, int(0.6 * S)))
        lay = lay.filter(ImageFilter.GaussianBlur(0.4 * S))
        im.alpha_composite(lay)
    return im


def flowers(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    for k in range(rng.randint(26, 36)):                                       # clover trefoils
        x, y = 64 + rng.gauss(0, 22), 64 + rng.gauss(0, 18); s = rng.uniform(2.2, 3.2); a = rng.uniform(0, 6.28)
        for j in range(3):
            b = a + j * 2.094
            px, py = x + math.cos(b) * s, y + math.sin(b) * s
            d.ellipse(sc([(px - s, py - s), (px + s, py + s)]), fill=rng.choice([(74, 128, 60, 255), (86, 142, 70, 255)]), outline=(40, 70, 34, 255))
            d.arc(sc([(px - s * 0.5, py - s * 0.5), (px + s * 0.5, py + s * 0.5)]), 0, 300, fill=(170, 200, 150, 200), width=max(1, int(0.4 * S)))
    for k in range(rng.randint(3, 5)):                                         # white clover heads
        x, y = 64 + rng.gauss(0, 20), 64 + rng.gauss(0, 16)
        for j in range(12):
            a = j / 12.0 * 6.283
            d.ellipse(sc([(x + math.cos(a) * 2.2 - 1.2, y + math.sin(a) * 2.2 - 1.2), (x + math.cos(a) * 2.2 + 1.2, y + math.sin(a) * 2.2 + 1.2)]), fill=(240, 236, 220, 255))
        d.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=(226, 214, 190, 255))
    for k in range(rng.randint(8, 13)):                                        # buttercups, five glossy petals
        x, y = 64 + rng.gauss(0, 20), 64 + rng.gauss(0, 17); s = rng.uniform(2.6, 3.4); a = rng.uniform(0, 6.28)
        for j in range(5):
            b = a + j * 1.2566
            px, py = x + math.cos(b) * s * 0.9, y + math.sin(b) * s * 0.9
            d.ellipse(sc([(px - s * 0.75, py - s * 0.75), (px + s * 0.75, py + s * 0.75)]), fill=(250, 214, 40, 255), outline=(150, 110, 20, 255))
        d.ellipse(sc([(x - s * 0.45, y - s * 0.45), (x + s * 0.45, y + s * 0.45)]), fill=(190, 160, 40, 255))
        d.ellipse(sc([(x - s * 0.9, y - s * 0.6), (x - s * 0.3, y - s * 0.1)]), fill=(255, 250, 200, 200))
    soft_shadow(im, lay, 50)
    im.alpha_composite(lay)
    return im


for n, sd in zip('ABC', (4501, 4502, 4503)):
    save(straw(sd), 'StrawWisps', 'StrawWisps' + n)
    save(pats(sd + 10), 'CowPats', 'CowPats' + n)
    save(flowers(sd + 20), 'Buttercups', 'Buttercups' + n)
print('ok')
